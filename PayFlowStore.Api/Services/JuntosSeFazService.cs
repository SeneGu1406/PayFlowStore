
using System.Net.Http.Headers;
using System.Net.Http.Json;
using PayFlowStore.Api.DTOs;

namespace PayFlowStore.Api.Services
{
    public class JuntosSeFazService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public JuntosSeFazService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<GatewayPaymentResponse> CreatePaymentAsync(
            int orderId,
            decimal amount)
        {
            var token = _configuration["JuntosSeFaz:Token"];

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException(
                    "Token do gateway não configurado.");
            }

            var requestBody = new
            {
                amount = amount,
                currency = "BRL",
                reference = $"payflow-order-{orderId}",
                method = "pix"
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Post, "payments");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Content = JsonContent.Create(requestBody);

            using var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var payment = await response.Content
                .ReadFromJsonAsync<GatewayPaymentResponse>();

            return payment ?? throw new InvalidOperationException(
                "O gateway retornou uma resposta vazia.");
        }

        public async Task<GatewayPaymentResponse> SimulatePaymentAsync(
            string transactionId,
            string action)
        {
            // Aceitamos somente duas ações de simulação
            if (action != "approve" && action != "decline")
            {
                throw new ArgumentException(
                    "Ação de simulação inválida.");
            }

            // Recupera a credencial dos User Secrets
            var token = _configuration["JuntosSeFaz:Token"];

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException(
                    "Token do gateway não configurado.");
            }

            // Monta o endereço relativo da operação
            var endpoint =
                $"payments/{Uri.EscapeDataString(transactionId)}/{action}";

            using var request = new HttpRequestMessage(
                HttpMethod.Post, endpoint);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Content = JsonContent.Create(new
            {
                reason = "teste_payflow_store"
            });

            // Envia a requisição ao gateway
            using var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            // Converte a resposta JSON para nosso DTO
            var result = await response.Content
                .ReadFromJsonAsync<GatewayPaymentResponse>();

            return result ?? throw new InvalidOperationException(
                "Resposta vazia do gateway.");
        }
    }
}
