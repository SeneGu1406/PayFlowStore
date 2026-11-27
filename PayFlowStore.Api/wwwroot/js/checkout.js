
const checkoutForm = document.getElementById("checkoutForm");
const submitButton = document.getElementById("submitOrder");
const messageElement = document.getElementById("checkoutMessage");

const quantityInput = document.getElementById("quantity");

const productName = document.getElementById("productName");
const productDescription = document.getElementById("productDescription");

const unitPrice = document.getElementById("unitPrice");
const totalPrice = document.getElementById("totalPrice");
const summaryQuantity = document.getElementById("summaryQuantity");

const orderSuccess = document.getElementById("orderSuccess");
const successDescription = document.getElementById("successDescription");

const moneyFormatter = new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL"
});

let selectedProduct = null;
let orderCreated = false;
// -----------------------------------------
// Mostrar mensagens ao usuário
// -----------------------------------------

function showMessage(message, type = "") {
    messageElement.textContent = message;
    messageElement.className = `message ${type}`;
}

// -----------------------------------------
// Atualizar o valor estimado do pedido
// -----------------------------------------

function updateTotal() {
    if (!selectedProduct) {
        return;
    }

    const quantity = Number(quantityInput.value);

    if (!Number.isInteger(quantity) ||
        quantity < 1 ||
        quantity > 100) {

        totalPrice.textContent = "—";
        summaryQuantity.textContent = "—";
        return;
    }

    summaryQuantity.textContent = quantity;

    const estimatedTotal = selectedProduct.price * quantity;

    totalPrice.textContent =
        moneyFormatter.format(estimatedTotal);
}

// -----------------------------------------
// Consultar o produto na API
// -----------------------------------------

async function loadSelectedProduct() {
    const productId = Number(
        sessionStorage.getItem("selectedProductId")
    );

    if (!Number.isInteger(productId) || productId <= 0) {
        showMessage(
            "Nenhum produto selecionado. Volte ao catálogo.",
            "error"
        );
        productName.textContent = "Produto não selecionado";
        return;
    }

    try {
        showMessage("Carregando produto...");

        const response = await fetch(
            `/api/products/${productId}`
        );

        if (!response.ok) {
            throw new Error("Produto não encontrado.");
        }

        selectedProduct = await response.json();

        if (!selectedProduct.active) {
            throw new Error("Produto indisponível.");
        }

        productName.textContent = selectedProduct.name;

        productDescription.textContent =
            selectedProduct.description || "";

        unitPrice.textContent =
            moneyFormatter.format(selectedProduct.price);

        updateTotal();

        submitButton.disabled = false;
        showMessage("");

    } catch (error) {
        console.error(error);
        selectedProduct = null;

        productName.textContent = "Produto indisponível";
        submitButton.disabled = true;

        showMessage(
            "Não foi possível carregar o produto. Volte ao catálogo.",
            "error"
        );
    }
}

// -----------------------------------------
// Enviar pedido para nossa API
// -----------------------------------------

checkoutForm.addEventListener("submit", async (event) => {

    // Impede o recarregamento automático da página
    event.preventDefault();

    if (orderCreated || submitButton.disabled) {
        return;
    }

    if (!selectedProduct) {
        showMessage("Selecione um produto.", "error");
        return;
    }

    const customerName = document
        .getElementById("customerName")
        .value.trim();

    const customerEmail = document
        .getElementById("customerEmail")
        .value.trim();

    const quantity = Number(quantityInput.value);

    if (!customerName || !customerEmail ||
        !Number.isInteger(quantity) ||
        quantity < 1 || quantity > 100) {

        showMessage(
            "Confira os dados informados.",
            "error"
        );
        return;
    }

    // Objeto enviado ao OrdersController
    const orderData = {
        customerName: customerName,
        customerEmail: customerEmail,
        productId: selectedProduct.id,
        quantity: quantity
    };

    try {
        submitButton.disabled = true;
        submitButton.textContent = "Criando pedido...";

        showMessage("Enviando pedido...");

        const response = await fetch("/api/orders", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(orderData)
        });

        const result = await response.json();

        if (!response.ok) {
            throw new Error(
                result.message ||
                result.title ||
                "Não foi possível criar o pedido."
            );
        }

        // Guardar apenas o identificador do pedido
        sessionStorage.setItem(
            "payflowOrderId",
            String(result.id)
        );


        // Marcar o pedido como criado
        orderCreated = true;

        // Manter os dados visíveis, mas impedir alterações
        document.getElementById("customerName").readOnly = true;
        document.getElementById("customerEmail").readOnly = true;
        quantityInput.readOnly = true;

        // Bloquear um novo envio
        submitButton.disabled = true;
        submitButton.textContent = "Pedido confirmado";

        // Mostrar a confirmação sem esconder o formulário
        orderSuccess.hidden = false;

        successDescription.textContent =
            `Pedido nº ${result.id} criado no valor de ` +
            `${moneyFormatter.format(result.totalAmount)}.`;

        showMessage("");


    } catch (error) {
        console.error(error);

        showMessage(
            error.message || "Erro ao criar pedido.",
            "error"
        );

    } finally {
        if (!orderCreated) {
            submitButton.disabled = false;
            submitButton.textContent = "Confirmar pedido";
        }
    }
});

// Atualiza o resumo quando a quantidade muda
quantityInput.addEventListener("input", updateTotal);

// Carrega o produto ao abrir o checkout
loadSelectedProduct();
