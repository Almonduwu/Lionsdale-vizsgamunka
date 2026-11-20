interface Product {
    id: number;
    name: string;
    price: string;
    category: string;
}

interface OrderRow {
    order_id: number;
    customer_name: string;
    product_name: string;
    quantity: number;
    total_amount: string;
    order_date: string;
}

interface ProductsResponse {
    success: boolean;
    products?: Product[];
    error?: string;
}

interface OrdersResponse {
    success: boolean;
    orders?: OrderRow[];
    error?: string;
}

interface PlaceOrderResponse {
    success: boolean;
    order?: {
        order_id: number;
        customer_name: string;
        product_name: string;
        quantity: number;
        total_amount: string;
    };
    error?: string;
}

type ViewMode = 'menu' | 'orders';

const btnMenu = document.getElementById('btnMenu') as HTMLButtonElement;
const btnOrders = document.getElementById('btnOrders') as HTMLButtonElement;
const tableHead = document.getElementById('tableHead') as HTMLTableSectionElement;
const tableBody = document.getElementById('tableBody') as HTMLTableSectionElement;

const selectProduct = document.getElementById('selectProduct') as HTMLSelectElement;
const txtCustomerName = document.getElementById('txtCustomerName') as HTMLInputElement;
const numQuantity = document.getElementById('numQuantity') as HTMLInputElement;
const btnPlaceOrder = document.getElementById('btnPlaceOrder') as HTMLButtonElement;
const statusMessage = document.getElementById('statusMessage') as HTMLDivElement;

let currentView: ViewMode = 'menu';

function setStatus(message: string, isError = false): void {
    statusMessage.textContent = message;
    statusMessage.style.color = isError ? '#b91c1c' : '#15803d';
}

function setOrderFormEnabled(enabled: boolean): void {
    selectProduct.disabled = !enabled;
    txtCustomerName.disabled = !enabled;
    numQuantity.disabled = !enabled;
    btnPlaceOrder.disabled = !enabled;
}

async function loadProducts(): Promise<void> {
    currentView = 'menu';
    setOrderFormEnabled(true);

    try {
        const response = await fetch('api/get_products.php');
        const data = (await response.json()) as ProductsResponse;

        if (!response.ok || !data.success || !data.products) {
            throw new Error(data.error ?? 'Failed to load products.');
        }

        renderProductsTable(data.products);
        populateProductSelect(data.products);
    } catch (err) {
        const msg = err instanceof Error ? err.message : 'Unexpected error loading products.';
        setStatus(msg, true);
    }
}

function renderProductsTable(products: Product[]): void {
    tableHead.innerHTML = `
        <tr>
            <th>ID</th>
            <th>Name</th>
            <th>Category</th>
            <th>Price</th>
        </tr>
    `;

    if (products.length === 0) {
        tableBody.innerHTML = `<tr><td colspan="4">No products found.</td></tr>`;
        return;
    }

    tableBody.innerHTML = products
        .map(
            (p) => `
            <tr data-product-id="${p.id}">
                <td>${p.id}</td>
                <td>${escapeHtml(p.name)}</td>
                <td>${escapeHtml(p.category)}</td>
                <td>${Number(p.price).toFixed(2)}</td>
            </tr>
        `
        )
        .join('');

    // Clicking a row in the menu table selects that product in the order dropdown
    tableBody.querySelectorAll('tr[data-product-id]').forEach((row) => {
        row.addEventListener('click', () => {
            const id = row.getAttribute('data-product-id');
            if (id) {
                selectProduct.value = id;
            }
        });
    });
}

function populateProductSelect(products: Product[]): void {
    const previousValue = selectProduct.value;
    selectProduct.innerHTML = products
        .map(
            (p) =>
                `<option value="${p.id}">${escapeHtml(p.name)} (${Number(p.price).toFixed(2)})</option>`
        )
        .join('');

    if (previousValue && products.some((p) => String(p.id) === previousValue)) {
        selectProduct.value = previousValue;
    }
}

async function loadOrders(): Promise<void> {
    currentView = 'orders';
    setOrderFormEnabled(false);

    try {
        const response = await fetch('api/get_orders.php');
        const data = (await response.json()) as OrdersResponse;

        if (!response.ok || !data.success || !data.orders) {
            throw new Error(data.error ?? 'Failed to load orders.');
        }

        renderOrdersTable(data.orders);
    } catch (err) {
        const msg = err instanceof Error ? err.message : 'Unexpected error loading orders.';
        setStatus(msg, true);
    }
}

function renderOrdersTable(orders: OrderRow[]): void {
    tableHead.innerHTML = `
        <tr>
            <th>Order ID</th>
            <th>Customer</th>
            <th>Product</th>
            <th>Qty</th>
            <th>Total</th>
            <th>Date</th>
        </tr>
    `;

    if (orders.length === 0) {
        tableBody.innerHTML = `<tr><td colspan="6">No orders placed yet.</td></tr>`;
        return;
    }

    tableBody.innerHTML = orders
        .map(
            (o) => `
            <tr>
                <td>${o.order_id}</td>
                <td>${escapeHtml(o.customer_name)}</td>
                <td>${escapeHtml(o.product_name)}</td>
                <td>${o.quantity}</td>
                <td>${Number(o.total_amount).toFixed(2)}</td>
                <td>${escapeHtml(o.order_date)}</td>
            </tr>
        `
        )
        .join('');
}

async function placeOrder(): Promise<void> {
    if (currentView !== 'menu') {
        setStatus('Switch to Menu view before placing an order.', true);
        return;
    }

    const customerName = txtCustomerName.value.trim();
    const productId = Number(selectProduct.value);
    const quantity = Number(numQuantity.value);

    if (!customerName) {
        setStatus('Please enter a customer name.', true);
        return;
    }

    if (!Number.isInteger(productId) || productId <= 0 || !Number.isInteger(quantity) || quantity <= 0) {
        setStatus('Please choose a valid product and quantity.', true);
        return;
    }

    btnPlaceOrder.disabled = true;

    try {
        const response = await fetch('api/place_order.php', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                customer_name: customerName,
                product_id: productId,
                quantity: quantity,
            }),
        });

        const data = (await response.json()) as PlaceOrderResponse;

        if (!response.ok || !data.success || !data.order) {
            throw new Error(data.error ?? 'Failed to place order.');
        }

        setStatus(
            `Order #${data.order.order_id} saved for ${data.order.customer_name} (${data.order.quantity}x ${data.order.product_name} — ${data.order.total_amount}).`
        );

        txtCustomerName.value = '';
        numQuantity.value = '1';
    } catch (err) {
        const msg = err instanceof Error ? err.message : 'Error submitting order.';
        setStatus(msg, true);
    } finally {
        if (currentView === 'menu') {
            btnPlaceOrder.disabled = false;
        }
    }
}

function escapeHtml(text: string): string {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

btnMenu.addEventListener('click', () => {
    void loadProducts();
});

btnOrders.addEventListener('click', () => {
    void loadOrders();
});

btnPlaceOrder.addEventListener('click', () => {
    void placeOrder();
});

document.addEventListener('DOMContentLoaded', () => {
    void loadProducts();
});