<?php
require_once __DIR__ . '/db.php';

try {
    $sql = 'SELECT
                o.id AS order_id,
                o.customer_name,
                p.name AS product_name,
                oi.quantity,
                o.total_amount,
                o.order_date
            FROM orders o
            JOIN order_items oi ON o.id = oi.order_id
            JOIN products p ON oi.product_id = p.id
            ORDER BY o.id DESC';

    $stmt = $pdo->query($sql);
    $orders = $stmt->fetchAll();

    echo json_encode([
        'success' => true,
        'orders' => $orders,
    ]);
} catch (PDOException $e) {
    http_response_code(500);
    echo json_encode([
        'success' => false,
        'error' => 'Failed to load orders: ' . $e->getMessage(),
    ]);
}