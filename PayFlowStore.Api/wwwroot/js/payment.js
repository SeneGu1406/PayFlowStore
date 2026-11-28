
const orderNumber = document.getElementById("orderNumber");
const orderProduct = document.getElementById("orderProduct");
const orderQuantity = document.getElementById("orderQuantity");
const orderStatus = document.getElementById("orderStatus");
const orderTotal = document.getElementById("orderTotal");

const startButton = document.getElementById("startPayment");
const refreshButton = document.getElementById("refreshPayment");

const paymentDetails = document.getElementById("paymentDetails");
const paymentStatus = document.getElementById("paymentStatus");
const internalPaymentId = document.getElementById("internalPaymentId");
const transactionId = document.getElementById("transactionId");
const pixCode = document.getElementById("pixCode");
const messageElement = document.getElementById("paymentMessage");

const moneyFormatter = new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL"
});

// Recupera o pedido criado no checkout
const orderId = Number(
    sessionStorage.getItem("payflowOrderId")
);

// Cada pedido tem sua própria chave de pagamento
const paymentStorageKey = `payflowPaymentId:${orderId}`;

let currentOrder = null;
let currentPayment = null;

// ------------------------------------------
// Mensagens para o usuário
// ------------------------------------------

function showMessage(text, type = "") {
    messageElement.textContent = text;
    messageElement.className = `message ${type}`;
}

// ------------------------------------------
// Interpretar respostas da API
// ------------------------------------------

async function readApiResponse(response) {
    const data = await response.json();

    if (!response.ok) {
        throw new Error(
            data.message ||
            data.title ||
            `Erro HTTP ${response.status}`
        );
    }

    return data;
}

// ------------------------------------------
// Consultar o pedido no SQL Server
// ------------------------------------------

async function loadOrder() {
    const response = await fetch(
        `/api/orders/${orderId}`,
        { cache: "no-store" }
    );

    const order = await readApiResponse(response);

    currentOrder = order;

    orderNumber.textContent = `Pedido nº ${order.id}`;
    orderProduct.textContent = order.productName;
    orderQuantity.textContent = order.quantity;
    orderStatus.textContent = order.status;

    orderTotal.textContent =
        moneyFormatter.format(order.totalAmount);

    return order;
}

// ------------------------------------------
// Exibir os dados do pagamento
// ------------------------------------------

function displayPayment(payment) {
    currentPayment = payment;

    paymentDetails.hidden = false;
    startButton.hidden = true;

    internalPaymentId.textContent = payment.id;

    transactionId.textContent =
        payment.gatewayTransactionId || "Não informado";

    pixCode.textContent =
        payment.pixCode || "Não disponível";

    const labels = {
        PENDING: "Aguardando pagamento",
        APPROVED: "Aprovado (simulado)",
        DECLINED: "Recusado (simulado)"
    };

    paymentStatus.textContent =
        labels[payment.status] || payment.status;

    paymentStatus.className =
        `payment-status ${payment.status.toLowerCase()}`;
}

// ------------------------------------------
// Consultar um pagamento já existente
// ------------------------------------------

async function loadPayment(paymentId) {
    const response = await fetch(
        `/api/payments/${paymentId}`,
        { cache: "no-store" }
    );

    const payment = await readApiResponse(response);

    if (payment.orderId !== orderId) {
        throw new Error(
            "O pagamento não pertence ao pedido selecionado."
        );
    }

    displayPayment(payment);
    return payment;
}

// ------------------------------------------
// Iniciar um pagamento no gateway
// ------------------------------------------

async function startPayment() {
    if (!currentOrder ||
        currentPayment ||
        startButton.disabled) {
        return;
    }

    if (currentOrder.status !== "PENDING") {
        showMessage(
            "Este pedido não está aguardando pagamento.",
            "error"
        );
        return;
    }

    try {
        startButton.disabled = true;
        startButton.textContent = "Processando...";

        showMessage("Criando pagamento de demonstração...");

        const response = await fetch("/api/payments", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                orderId: orderId
            })
        });

        const payment = await readApiResponse(response);

        // Guarda o ID para recuperar o pagamento
        // mesmo após atualizar a página
        sessionStorage.setItem(
            paymentStorageKey,
            String(payment.id)
        );

        displayPayment(payment);

        showMessage(
            "Pagamento de teste criado com sucesso!",
            "success"
        );

    } catch (error) {
        console.error(error);

        showMessage(
            `${error.message} Se a solicitação já tiver ` +
            "criado um pagamento, não tente novamente " +
            "antes de verificar o registro.",
            "error"
        );

    } finally {
        if (!currentPayment) {
            startButton.disabled = false;
            startButton.textContent =
                "Iniciar pagamento de teste";
        }
    }
}

// ------------------------------------------
// Atualizar o status do pagamento
// ------------------------------------------

async function refreshPaymentStatus() {
    if (!currentPayment) {
        return;
    }

    try {
        refreshButton.disabled = true;

        showMessage("Consultando situação atual...");

        await loadPayment(currentPayment.id);
        await loadOrder();

        showMessage(
            "Informações atualizadas com sucesso!",
            "success"
        );

    } catch (error) {
        console.error(error);
        showMessage(error.message, "error");

    } finally {
        refreshButton.disabled = false;
    }
}

// ------------------------------------------
// Carregar a página
// ------------------------------------------

async function initializePaymentPage() {
    if (!Number.isInteger(orderId) || orderId <= 0) {
        showMessage(
            "Nenhum pedido selecionado. Volte ao catálogo.",
            "error"
        );
        return;
    }

    try {
        showMessage("Carregando pedido...");

        const order = await loadOrder();

        const savedPaymentId = Number(
            sessionStorage.getItem(paymentStorageKey)
        );

        if (Number.isInteger(savedPaymentId) &&
            savedPaymentId > 0) {

            await loadPayment(savedPaymentId);

            showMessage(
                "Pagamento recuperado com sucesso.",
                "success"
            );

        } else if (order.status === "PENDING") {
            startButton.disabled = false;
            showMessage(
                "Pedido carregado. Você pode iniciar o pagamento."
            );

        } else {
            startButton.hidden = true;

            showMessage(
                "Este pedido já foi processado.",
                "error"
            );
        }

    } catch (error) {
        console.error(error);

        startButton.disabled = true;
        showMessage(error.message, "error");
    }
}

// ------------------------------------------
// Eventos dos botões
// ------------------------------------------

startButton.addEventListener("click", startPayment);

refreshButton.addEventListener(
    "click",
    refreshPaymentStatus
);

// Inicializar
initializePaymentPage();
