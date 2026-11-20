<?php
require_once __DIR__ . '/db.php';

if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    http_response_code(405);
    echo json_encode(['success' => false, 'error' => 'Method not allowed.']);
    exit;
}

$rawInput = file_get_contents('php://input');
$data = json_decode($rawInput, true);

$customerName = isset($data['customer_name']) ? trim((string)$data['customer_name']) : '';
$productId = isset($data['product_id']) ? (int)$data['product_id'] : 0;
$quantity = isset($data['quantity']) ? (int)$data['quantity'] : 0;

if ($customerName === '') {
    http_response_code(400);
    echo json_encode(['success' => false, 'error' => 'Customer name is required.']);
    exit;
}

if ($productId <= 0 || $quantity <= 0) {
    http_response_code(400);
    echo json_encode(['success' => false, 'error' => 'Valid product and quantity are required.']);
    exit;
}

try {
    $pdo->beginTransaction();

    $productStmt = $pdo->prepare('SELECT id, name, price FROM products WHERE id = :id LIMIT 1');
    $productStmt->execute([':id' => $productId]);
    $product = $productStmt->fetch();

    if (!$product) {
        $pdo->rollBack();
        http_response_code(404);
        echo json_encode(['success' => false, 'error' => 'Selected product was not found.']);
        exit;
    }

    $unitPrice = (float)$product['price'];
    $totalAmount = round($unitPrice * $quantity, 2);

    $orderStmt = $pdo->prepare(
        'INSERT INTO orders (customer_name, total_amount) VALUES (:customer_name, :total_amount)'
    );
    $orderStmt->execute([
        ':customer_name' => $customerName,
        ':total_amount' => $totalAmount,
    ]);

    $orderId = (int)$pdo->lastInsertId();

    $itemStmt = $pdo->prepare(
        'INSERT INTO order_items (order_id, product_id, quantity) VALUES (:order_id, :product_id, :quantity)'
    );
    $itemStmt->execute([
        ':order_id' => $orderId,
        ':product_id' => $productId,
        ':quantity' => $quantity,
    ]);

    $pdo->commit();

    echo json_encode([
        'success' => true,
        'order' => [
            'order_id' => $orderId,
            'customer_name' => $customerName,
            'product_name' => $product['name'],
            'quantity' => $quantity,
            'total_amount' => number_format($totalAmount, 2, '.', ''),
        ],
    ]);
} catch (PDOException $e) {
    if ($pdo->inTransaction()) {
        $pdo->rollBack();
    }
    http_response_code(500);
    echo json_encode([
        'success' => false,
        'error' => 'Failed to place order: ' . $e->getMessage(),
    ]);
}