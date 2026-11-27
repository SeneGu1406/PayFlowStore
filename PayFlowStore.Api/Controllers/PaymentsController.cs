
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayFlowStore.Api.Data;
using PayFlowStore.Api.DTOs;
using PayFlowStore.Api.Models;
using PayFlowStore.Api.Services;
using System.Net;
using System.Text.Json;

namespace PayFlowStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        // Dependências utilizadas pelo Controller
        private readonly PayFlowDbContext _context;
        private readonly JuntosSeFazService _gateway;
        private readonly ILogger<PaymentsController> _logger;
        private readonly IHostEnvironment _environment;

        // Construtor: recebe as dependências do ASP.NET Core
        public PaymentsController(
            PayFlowDbContext context,
            JuntosSeFazService gateway,
            ILogger<PaymentsController> logger,
            IHostEnvironment environment)
        {
            _context = context;
            _gateway = gateway;
            _logger = logger;
            _environment = environment;
        }

        // ============================================
        // GET: api/payments/1
        // Consultar um pagamento pelo ID
        // ============================================
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PaymentResponse>> GetById(int id)
        {
            var payment = await _context.Payments
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PaymentResponse
                {
                    Id = p.Id,
                    OrderId = p.OrderId,
                    Gateway = p.Gateway,
                    GatewayTransactionId = p.GatewayTransactionId,
                    Amount = p.Amount,
                    Method = p.Method,
                    Status = p.Status,
                    PixCode = p.PixCode,
                    CreatedAt = p.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (payment == null)
            {
                return NotFound(new
                {
                    message = "Pagamento não encontrado."
                });
            }

            return Ok(payment);
        }

        // ============================================
        // POST: api/payments
        // Criar um pagamento no gateway
        // ============================================
        [HttpPost]
        public async Task<ActionResult<PaymentResponse>> Create(
            [FromBody] CreatePaymentRequest request)
        {
            // 1. Consultar o pedido
            var order = await _context.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == request.OrderId);

            if (order == null)
            {
                return NotFound(new
                {
                    message = "Pedido não encontrado."
                });
            }

            // 2. Verificar se o pedido está pendente
            if (order.Status != "PENDING")
            {
                return Conflict(new
                {
                    message = "Este pedido não está aguardando pagamento."
                });
            }

            // 3. Verificar se já existe um pagamento
            var exists = await _context.Payments
                .AnyAsync(p => p.OrderId == order.Id);

            if (exists)
            {
                return Conflict(new
                {
                    message = "Este pedido já possui um pagamento."
                });
            }

            // 4. Solicitar pagamento ao gateway
            GatewayPaymentResponse gatewayPayment;

            try
            {
                gatewayPayment = await _gateway.CreatePaymentAsync(
                    order.Id,
                    order.TotalAmount);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "Falha HTTP no gateway para o pedido {OrderId}",
                    order.Id);

                return StatusCode(502, new
                {
                    message = "Falha na comunicação com o gateway."
                });
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogWarning(ex,
                    "Tempo limite do gateway para o pedido {OrderId}",
                    order.Id);

                return StatusCode(504, new
                {
                    message = "O gateway demorou para responder."
                });
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex,
                    "Resposta JSON inválida do gateway.");

                return StatusCode(502, new
                {
                    message = "Resposta inválida do gateway."
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex,
                    "Erro de configuração da integração.");

                return StatusCode(503, new
                {
                    message = "Integração indisponível."
                });
            }

            // 5. Validar a resposta do Sandbox
            if (!gatewayPayment.Simulated ||
                gatewayPayment.Environment != "staging" ||
                string.IsNullOrWhiteSpace(gatewayPayment.Id) ||
                gatewayPayment.Status != "pending")
            {
                return StatusCode(502, new
                {
                    message = "Resposta inesperada do Sandbox."
                });
            }

            // 6. Criar o registro do pagamento
            var payment = new Payment
            {
                OrderId = order.Id,
                Gateway = "JuntosSeFaz",
                GatewayTransactionId = gatewayPayment.Id,
                Amount = order.TotalAmount,
                Method = "pix",
                Status = "PENDING",
                PixCode = gatewayPayment.PixCode,
                CreatedAt = DateTime.UtcNow
            };

            // 7. Salvar no banco
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            // 8. Preparar a resposta
            var result = new PaymentResponse
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Gateway = payment.Gateway,
                GatewayTransactionId = payment.GatewayTransactionId,
                Amount = payment.Amount,
                Method = payment.Method,
                Status = payment.Status,
                PixCode = payment.PixCode,
                CreatedAt = payment.CreatedAt
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = payment.Id },
                result);
        }

        // ============================================
        // POST: api/payments/1/simulate
        // Simular aprovação ou recusa
        // ============================================
        [HttpPost("{id:int}/simulate")]
        public async Task<IActionResult> Simulate(
            int id,
            [FromBody] SimulatePaymentRequest request)
        {
            // 1. Permitir simulações apenas localmente
            // e em ambiente de desenvolvimento
            var remoteIp = HttpContext.Connection.RemoteIpAddress;

            if (!_environment.IsDevelopment() ||
                remoteIp == null ||
                !IPAddress.IsLoopback(remoteIp))
            {
                return NotFound();
            }

            // 2. Validar a ação recebida
            var action = request.Action.Trim().ToLowerInvariant();

            if (action != "approve" && action != "decline")
            {
                return BadRequest(new
                {
                    message = "Utilize approve ou decline."
                });
            }

            // 3. Consultar o pagamento e o pedido relacionado
            var payment = await _context.Payments
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (payment == null)
            {
                return NotFound(new
                {
                    message = "Pagamento não encontrado."
                });
            }

            // 4. Verificar se ambos estão pendentes
            if (payment.Status != "PENDING" ||
                payment.Order.Status != "PENDING")
            {
                return Conflict(new
                {
                    message = "O pagamento não está pendente."
                });
            }

            // 5. Verificar o identificador externo
            if (string.IsNullOrWhiteSpace(
                payment.GatewayTransactionId))
            {
                return Conflict(new
                {
                    message = "Pagamento sem identificador externo."
                });
            }

            // 6. Solicitar a simulação ao gateway
            GatewayPaymentResponse gatewayResult;

            try
            {
                gatewayResult = await _gateway.SimulatePaymentAsync(
                    payment.GatewayTransactionId,
                    action);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "Falha HTTP ao simular pagamento {PaymentId}",
                    id);

                return StatusCode(502, new
                {
                    message = "Falha na comunicação com o gateway."
                });
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogWarning(ex,
                    "Timeout ao simular pagamento {PaymentId}",
                    id);

                return StatusCode(504, new
                {
                    message = "O gateway demorou para responder."
                });
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex,
                    "JSON inválido ao simular pagamento {PaymentId}",
                    id);

                return StatusCode(502, new
                {
                    message = "Resposta inválida do gateway."
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex,
                    "Erro de configuração ao simular pagamento {PaymentId}",
                    id);

                return StatusCode(503, new
                {
                    message = "Integração indisponível."
                });
            }

            // 7. Determinar o status esperado
            var expectedStatus = action == "approve"
                ? "approved"
                : "declined";

            // 8. Validar a resposta do gateway
            if (!gatewayResult.Simulated ||
                gatewayResult.Environment != "staging" ||
                gatewayResult.Id != payment.GatewayTransactionId ||
                !string.Equals(
                    gatewayResult.Status,
                    expectedStatus,
                    StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(502, new
                {
                    message = "Resposta inesperada do Sandbox."
                });
            }

            // 9. Atualizar os status no banco
            payment.Status = action == "approve"
                ? "APPROVED"
                : "DECLINED";

            payment.Order.Status = action == "approve"
                ? "PAID"
                : "PAYMENT_DECLINED";

            // 10. Salvar as alterações
            await _context.SaveChangesAsync();

            // 11. Retornar o resultado da simulação
            return Ok(new
            {
                paymentId = payment.Id,
                orderId = payment.OrderId,
                paymentStatus = payment.Status,
                orderStatus = payment.Order.Status,
                simulated = true
            });
        }
    }
}
