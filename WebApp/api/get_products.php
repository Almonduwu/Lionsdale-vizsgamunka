<?php
require_once __DIR__ . '/db.php';

try {
    $stmt = $pdo->query('SELECT id, name, price, category FROM products ORDER BY id ASC');
    $products = $stmt->fetchAll();

    echo json_encode([
        'success' => true,
        'products' => $products,
    ]);
} catch (PDOException $e) {
    http_response_code(500);
    echo json_encode([
        'success' => false,
        'error' => 'Failed to load products: ' . $e->getMessage(),
    ]);
}