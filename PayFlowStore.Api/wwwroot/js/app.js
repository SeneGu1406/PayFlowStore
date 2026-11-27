
const productsContainer = document.getElementById("products");
const messageElement = document.getElementById("message");

const moneyFormatter = new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL"
});

function showMessage(message, type = "") {
    messageElement.textContent = message;
    messageElement.className = `message ${type}`;
}

// Busca os produtos cadastrados na nossa API
async function loadProducts() {
    try {
        showMessage("Carregando produtos...");

        const response = await fetch("/api/products");

        if (!response.ok) {
            throw new Error(`Erro HTTP: ${response.status}`);
        }

        const products = await response.json();

        productsContainer.replaceChildren();

        if (products.length === 0) {
            showMessage("Nenhum produto disponível no momento.");
            return;
        }

        showMessage(`${products.length} produto(s) disponível(is).`);

        products.forEach(product => {
            const card = document.createElement("article");
            card.className = "product-card";

            const image = document.createElement("div");
            image.className = "product-image";
            image.textContent = "📦";

            const name = document.createElement("h3");
            name.textContent = product.name;

            const description = document.createElement("p");
            description.textContent =
                product.description || "Produto disponível.";

            const price = document.createElement("div");
            price.className = "product-price";
            price.textContent = moneyFormatter.format(product.price);

            const button = document.createElement("button");
            button.className = "btn-primary";
            button.type = "button";
            button.textContent = "Selecionar produto";

            button.addEventListener("click", () => {
                sessionStorage.setItem(
                    "selectedProductId",
                    String(product.id)
                );

                window.location.href = "/checkout.html";
            });

            card.append(
                image,
                name,
                description,
                price,
                button
            );

            productsContainer.appendChild(card);
        });

    } catch (error) {
        console.error("Erro ao carregar produtos:", error);

        showMessage(
            "Não foi possível carregar os produtos. Verifique a API.",
            "error"
        );
    }
}

// Executa a função ao carregar a página
loadProducts();
