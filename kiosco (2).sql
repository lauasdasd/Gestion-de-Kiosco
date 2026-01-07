-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 11-11-2025 a las 19:06:23
-- Versión del servidor: 8.0.41
-- Versión de PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `kiosco`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `caja`
--

CREATE TABLE `caja` (
  `idcaja` int NOT NULL,
  `idusuario` int DEFAULT NULL,
  `fecha_apertura` datetime DEFAULT NULL,
  `fecha_cierre` datetime DEFAULT NULL,
  `monto_apertura` decimal(10,2) DEFAULT NULL,
  `total_esperado` decimal(10,2) DEFAULT NULL,
  `total_real` decimal(10,2) DEFAULT NULL,
  `diferencia` decimal(10,2) DEFAULT NULL,
  `estado` enum('Abierta','Cerrada') DEFAULT 'Abierta'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `caja`
--

INSERT INTO `caja` (`idcaja`, `idusuario`, `fecha_apertura`, `fecha_cierre`, `monto_apertura`, `total_esperado`, `total_real`, `diferencia`, `estado`) VALUES
(14, 5, '2025-11-04 16:28:50', '2025-11-04 16:32:47', 5000.00, 8750.00, 8750.00, 0.00, 'Cerrada'),
(15, 5, '2025-11-04 16:33:27', '2025-11-04 16:33:50', 2000.00, 2000.00, 1000.00, -1000.00, 'Cerrada'),
(16, 5, '2025-11-04 16:47:25', '2025-11-04 16:47:50', 2000.00, 2000.00, 2000.00, 0.00, 'Cerrada'),
(17, 5, '2025-11-04 16:49:03', '2025-11-04 16:53:22', 5000.00, 4300.00, 4000.00, -300.00, 'Cerrada'),
(18, 5, '2025-11-04 16:54:07', '2025-11-04 16:55:46', 2000.00, 2000.00, 0.00, -2000.00, 'Cerrada'),
(19, 5, '2025-11-04 19:21:49', '2025-11-04 19:23:08', 5000.00, 5000.00, 5000.00, 0.00, 'Cerrada'),
(20, 5, '2025-11-04 19:26:28', '2025-11-04 19:27:36', 2000.00, 2000.00, 2000.00, 0.00, 'Cerrada'),
(21, 5, '2025-11-04 19:29:44', '2025-11-04 19:31:08', 2000.00, 2000.00, 0.00, -2000.00, 'Cerrada'),
(22, 5, '2025-11-05 12:21:45', '2025-11-05 12:23:17', 2000.00, 2000.00, 2000.00, 0.00, 'Cerrada'),
(23, 5, '2025-11-05 20:38:13', '2025-11-05 20:38:57', 1000.00, 1000.00, 1000.00, 0.00, 'Cerrada'),
(24, 5, '2025-11-05 20:39:48', '2025-11-05 20:50:37', 200.00, 200.00, 200.00, 0.00, 'Cerrada'),
(25, 5, '2025-11-05 20:51:20', '2025-11-05 20:51:59', 0.00, 0.00, 0.00, 0.00, 'Cerrada'),
(26, 5, '2025-11-05 21:20:51', '2025-11-05 21:22:13', 5000.00, 5000.00, 5000.00, 0.00, 'Cerrada'),
(27, 5, '2025-11-05 22:28:08', '2025-11-05 22:33:23', 3000.00, 3500.00, 3000.00, -500.00, 'Cerrada'),
(28, 5, '2025-11-06 11:58:27', '2025-11-06 14:04:11', 10000.00, 10000.00, 10000.00, 0.00, 'Cerrada'),
(29, 5, '2025-11-06 14:21:56', '2025-11-06 14:31:59', 1000.00, 3200.00, 3200.00, 0.00, 'Cerrada'),
(30, 5, '2025-11-06 15:27:08', '2025-11-06 15:32:07', 1000.00, 1000.00, 1000.00, 0.00, 'Cerrada'),
(31, 5, '2025-11-11 11:42:50', '2025-11-11 11:43:41', 2000.00, 2000.00, 2000.00, 0.00, 'Cerrada'),
(32, 5, '2025-11-11 11:55:30', '2025-11-11 11:56:25', 2000.00, 2000.00, 2000.00, 0.00, 'Cerrada'),
(33, 5, '2025-11-11 13:56:53', '2025-11-11 13:57:37', 1000.00, 1000.00, 0.00, -1000.00, 'Cerrada');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `categoria`
--

CREATE TABLE `categoria` (
  `idcategoria` int NOT NULL,
  `nombre` varchar(45) DEFAULT NULL,
  `porcentaje_ganancia` decimal(5,2) NOT NULL DEFAULT '0.00'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `categoria`
--

INSERT INTO `categoria` (`idcategoria`, `nombre`, `porcentaje_ganancia`) VALUES
(1, 'Bebidas', 0.00),
(2, 'Snacks', 0.00),
(3, 'Limpieza', 0.00),
(4, 'Lácteos', 10.00);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `compras`
--

CREATE TABLE `compras` (
  `idcompras` int NOT NULL,
  `idpersona` int DEFAULT NULL,
  `idusuario` int DEFAULT NULL,
  `total` int NOT NULL,
  `fecha` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `compras`
--

INSERT INTO `compras` (`idcompras`, `idpersona`, `idusuario`, `total`, `fecha`) VALUES
(27, 5, 4, 15200, '2025-10-01 10:35:00'),
(28, 5, 4, 9800, '2025-10-08 15:10:00'),
(29, 5, 4, 12750, '2025-10-15 09:20:00'),
(30, 5, 4, 8600, '2025-10-22 11:45:00'),
(31, 9, 4, 11300, '2025-10-03 14:10:00'),
(32, 9, 4, 14950, '2025-10-09 16:25:00'),
(33, 9, 4, 10100, '2025-10-17 13:55:00'),
(34, 9, 4, 9400, '2025-10-25 10:00:00');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `cuenta_corriente`
--

CREATE TABLE `cuenta_corriente` (
  `idcuenta_corriente` int NOT NULL,
  `idpersona` int NOT NULL,
  `saldo_total` decimal(10,2) NOT NULL,
  `saldo_pendiente` decimal(10,2) NOT NULL,
  `fecha_creacion` datetime DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `cuenta_corriente`
--

INSERT INTO `cuenta_corriente` (`idcuenta_corriente`, `idpersona`, `saldo_total`, `saldo_pendiente`, `fecha_creacion`) VALUES
(11, 10, 6150.00, 700.00, '2025-10-30 12:40:24'),
(12, 8, 6700.00, 2700.00, '2025-10-30 15:41:32');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `detalle_compra`
--

CREATE TABLE `detalle_compra` (
  `iddetalle_compra` int NOT NULL,
  `idcompra` int DEFAULT NULL,
  `idproducto` int DEFAULT NULL,
  `cantidad` int NOT NULL,
  `precio_compra` float NOT NULL,
  `precio_venta` float NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `detalle_compra`
--

INSERT INTO `detalle_compra` (`iddetalle_compra`, `idcompra`, `idproducto`, `cantidad`, `precio_compra`, `precio_venta`) VALUES
(5, 27, 6, 20, 850, 2541),
(6, 27, 8, 30, 250, 440),
(7, 27, 18, 15, 90, 150),
(8, 28, 10, 10, 600, 950),
(9, 28, 14, 20, 780, 1200),
(10, 28, 20, 10, 450, 900),
(11, 29, 7, 25, 900, 1650),
(12, 29, 16, 15, 750, 1100),
(13, 29, 19, 20, 600, 950),
(14, 30, 11, 15, 400, 715),
(15, 30, 13, 20, 850, 1430),
(16, 30, 21, 10, 950, 1600),
(17, 31, 9, 25, 700, 1210),
(18, 31, 12, 30, 650, 1000),
(19, 31, 15, 10, 520, 850),
(20, 32, 17, 20, 580, 900),
(21, 32, 19, 15, 480, 750),
(22, 32, 21, 8, 950, 1400),
(23, 33, 9, 10, 700, 1210),
(24, 33, 12, 12, 650, 1000),
(25, 33, 15, 15, 520, 850),
(26, 34, 9, 18, 700, 1210),
(27, 34, 12, 20, 650, 1000),
(28, 34, 15, 12, 520, 850);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `detalle_venta`
--

CREATE TABLE `detalle_venta` (
  `iddetalle_venta` int NOT NULL,
  `idventa` int DEFAULT NULL,
  `idproducto` int DEFAULT NULL,
  `cantidad` int NOT NULL,
  `precio` decimal(10,2) NOT NULL,
  `monto_pagado` decimal(10,2) NOT NULL DEFAULT '0.00',
  `estado` enum('Pendiente','Cancelado') DEFAULT 'Pendiente'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `detalle_venta`
--

INSERT INTO `detalle_venta` (`iddetalle_venta`, `idventa`, `idproducto`, `cantidad`, `precio`, `monto_pagado`, `estado`) VALUES
(3, 66, 10, 1, 950.00, 0.00, 'Cancelado'),
(4, 67, 6, 1, 1200.00, 1200.00, 'Cancelado'),
(5, 68, 18, 1, 150.00, 150.00, 'Cancelado'),
(6, 69, 9, 1, 1100.00, 1100.00, 'Cancelado'),
(7, 70, 6, 1, 1200.00, 1200.00, 'Cancelado'),
(8, 71, 6, 1, 1200.00, 1200.00, 'Cancelado'),
(9, 72, 6, 1, 1200.00, 0.00, 'Cancelado'),
(10, 72, 10, 1, 950.00, 0.00, 'Cancelado'),
(11, 72, 9, 1, 1100.00, 0.00, 'Cancelado'),
(12, 73, 12, 1, 1000.00, 0.00, 'Cancelado'),
(13, 74, 18, 1, 150.00, 0.00, 'Cancelado'),
(14, 75, 7, 1, 1500.00, 1500.00, 'Cancelado'),
(15, 76, 6, 2, 1200.00, 0.00, 'Cancelado'),
(16, 76, 10, 2, 950.00, 0.00, 'Cancelado'),
(17, 77, 15, 3, 850.00, 0.00, 'Cancelado'),
(18, 78, 17, 1, 900.00, 0.00, 'Cancelado'),
(19, 79, 9, 5, 1100.00, 2800.00, 'Pendiente'),
(20, 80, 6, 1, 2200.00, 300.00, 'Pendiente'),
(21, 81, 6, 1, 2200.00, 0.00, 'Cancelado'),
(22, 83, 6, 1, 2200.00, 0.00, 'Cancelado');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `pagos_cuenta_corriente`
--

CREATE TABLE `pagos_cuenta_corriente` (
  `idpago` int NOT NULL,
  `idcuenta_corriente` int NOT NULL,
  `monto_pagado` decimal(10,2) NOT NULL,
  `fecha_pago` datetime DEFAULT CURRENT_TIMESTAMP,
  `tipo_pago` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `pagos_cuenta_corriente`
--

INSERT INTO `pagos_cuenta_corriente` (`idpago`, `idcuenta_corriente`, `monto_pagado`, `fecha_pago`, `tipo_pago`) VALUES
(32, 11, 1250.00, '2025-10-30 12:42:23', 'Efectivo'),
(33, 11, 100.00, '2025-10-30 12:43:04', 'Billetera virtual'),
(34, 11, 1100.00, '2025-10-30 14:43:43', 'Efectivo'),
(35, 11, 500.00, '2025-10-30 14:44:29', 'Efectivo'),
(36, 11, 700.00, '2025-10-30 15:10:59', 'Efectivo'),
(37, 12, 1000.00, '2025-10-30 15:43:48', 'Efectivo'),
(38, 11, 500.00, '2025-11-04 16:31:26', 'Efectivo'),
(39, 12, 3000.00, '2025-11-04 16:52:20', 'Billetera virtual'),
(40, 11, 1300.00, '2025-11-05 22:30:37', 'Efectivo');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `persona`
--

CREATE TABLE `persona` (
  `idpersona` int NOT NULL,
  `nombre` varchar(45) NOT NULL,
  `telefono` bigint DEFAULT NULL,
  `direccion` varchar(45) DEFAULT NULL,
  `email` varchar(45) NOT NULL,
  `proveedor` tinyint DEFAULT NULL,
  `cliente` tinyint DEFAULT NULL,
  `empleado` tinyint DEFAULT NULL,
  `tipo_documento` enum('DNI','CUIL') DEFAULT NULL,
  `nro_documento` bigint DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `persona`
--

INSERT INTO `persona` (`idpersona`, `nombre`, `telefono`, `direccion`, `email`, `proveedor`, `cliente`, `empleado`, `tipo_documento`, `nro_documento`) VALUES
(4, 'Juan Pérez', 1134567890, 'Av. Siempre Viva 123', 'juan@example.com', 0, 1, 1, 'DNI', 12345678),
(5, 'María Gómez', 1122334455, 'Calle Falsa 456', 'maria@example.com', 1, 0, 0, 'CUIL', 20234567891),
(6, 'Carlos Ruiz', 1144556677, 'Boulevard Central 789', 'carlos@example.com', 0, 0, 1, 'DNI', 34567890),
(7, 'Diego Maradona', 1136441234, 'Alverdi 765', 'maradona@gmail.com', 0, 0, 1, 'DNI', 87654321),
(8, 'Jeremias Cordeiro', 3644565925, 'sp', 'jere@gmail.com', 0, 1, 1, 'DNI', 43615412),
(9, 'Brian Merele', 3644689781, 'monse', 'brian@gmail.com', 1, 0, 1, 'DNI', 44186263),
(10, 'Lautaro Varga', 3644655649, 'belgrano', 'lauti@gmail.com', 0, 1, 0, 'DNI', 43457698),
(11, 'Martin Aguirre', 3644657649, '7 e 4 y 6 centro', 'martin@gmail.com', 0, 1, 0, 'DNI', 43654321),
(12, 'Lucas Hernandez', 3644989898, 'av 2 entre 3 y 5 centro', 'luquita@gmail.com', 0, 1, 0, 'DNI', 42698745),
(13, 'Jose Perez', 3644515253, 'San Martin 123', 'josesito@gmail.com', 0, 1, 0, 'DNI', 28654123),
(14, 'Consumidor Final', NULL, NULL, 'consumidorfinal@gmail.com', 0, 1, 0, 'DNI', 0);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `productos`
--

CREATE TABLE `productos` (
  `idproductos` int NOT NULL,
  `codigo_barra` varchar(100) DEFAULT NULL,
  `nombre` varchar(45) NOT NULL,
  `stock` int NOT NULL,
  `idcategoria` int DEFAULT NULL,
  `idproveedor` int DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `productos`
--

INSERT INTO `productos` (`idproductos`, `codigo_barra`, `nombre`, `stock`, `idcategoria`, `idproveedor`) VALUES
(6, '779000100001', 'Coca-Cola 1.5L', 16, 1, 5),
(7, '779000100002', 'Pepsi 1.5L', 29, 1, 9),
(8, '779000100003', 'Agua Villavicencio 2L', 40, 1, 5),
(9, '779000100004', 'Sprite 500ml', 43, 1, 9),
(10, '779000200001', 'Papas Lays Clásicas 95g', 31, 2, 5),
(11, '779000200002', 'Doritos Queso 90g', 20, 2, 9),
(12, '779000200003', 'Maní Salado 200g', 44, 2, 5),
(13, '779000200004', 'Turrón Arcor', 60, 2, 9),
(14, '779000300001', 'Lavandina Ayudín 1L', 15, 3, 5),
(15, '779000300002', 'Detergente Magistral 750ml', 22, 3, 9),
(16, '779000300003', 'Jabón en polvo Ariel 800g', 10, 3, 5),
(17, '779000300004', 'Desinfectante Poett Lavanda', 17, 3, 9),
(18, '779000400001', 'Leche La Serenísima 1L', 48, 4, 5),
(19, '779000400002', 'Yogur Ser Frutilla 190g', 35, 4, 9),
(20, '779000400003', 'Manteca Sancor 200g', 28, 4, 5),
(21, '779000400004', 'Queso Cremón 500g', 22, 4, 9);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `retiro`
--

CREATE TABLE `retiro` (
  `idretiro` int NOT NULL,
  `idpersona` int DEFAULT NULL,
  `fecha` datetime NOT NULL,
  `monto` float NOT NULL,
  `motivo` text
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `retiro`
--

INSERT INTO `retiro` (`idretiro`, `idpersona`, `fecha`, `monto`, `motivo`) VALUES
(2, 4, '2025-10-30 12:41:55', 500, 'Pago de proveedores'),
(3, 4, '2025-10-30 14:46:59', 1000, 'COMPRAS'),
(4, 4, '2025-10-30 14:49:05', -1000, 'GJHBLJ'),
(5, 4, '2025-11-04 16:52:57', 5000, 'pagar proveedor'),
(6, 4, '2025-11-05 22:32:11', 3000, 'Pago Proveedor');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `usuarios`
--

CREATE TABLE `usuarios` (
  `idusuarios` int NOT NULL,
  `clave` varchar(45) NOT NULL,
  `idpersona` int DEFAULT NULL,
  `rol` enum('admin','cajero') NOT NULL DEFAULT 'cajero'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `usuarios`
--

INSERT INTO `usuarios` (`idusuarios`, `clave`, `idpersona`, `rol`) VALUES
(2, '1234', 6, 'cajero'),
(3, '123', 7, 'admin'),
(4, '123', 8, 'admin'),
(5, '123', 4, 'cajero');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `ventas`
--

CREATE TABLE `ventas` (
  `idventas` int NOT NULL,
  `idpersona` int DEFAULT NULL,
  `idusuario` int DEFAULT NULL,
  `tipo_comprobante` enum('Ticket','Factura A','Factura B','Factura C') NOT NULL,
  `metodo_pago` enum('Efectivo','Tarjeta','Billetera Virtual','Cuenta Corriente') NOT NULL,
  `total` decimal(10,2) NOT NULL,
  `fecha` datetime NOT NULL,
  `enviado_por_email` tinyint(1) NOT NULL DEFAULT '0',
  `cuenta_cancelada` tinyint(1) NOT NULL DEFAULT '1'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Volcado de datos para la tabla `ventas`
--

INSERT INTO `ventas` (`idventas`, `idpersona`, `idusuario`, `tipo_comprobante`, `metodo_pago`, `total`, `fecha`, `enviado_por_email`, `cuenta_cancelada`) VALUES
(66, 8, 5, 'Ticket', 'Efectivo', 950.00, '2025-10-30 12:40:10', 0, 1),
(67, 10, 5, 'Ticket', 'Cuenta Corriente', 1200.00, '2025-10-30 12:40:24', 0, 1),
(68, 10, 5, 'Ticket', 'Cuenta Corriente', 150.00, '2025-10-30 12:40:50', 0, 1),
(69, 10, 5, 'Ticket', 'Cuenta Corriente', 1100.00, '2025-10-30 12:45:02', 0, 1),
(70, 10, 5, 'Ticket', 'Cuenta Corriente', 1200.00, '2025-10-30 14:44:11', 0, 1),
(71, 8, 5, 'Ticket', 'Cuenta Corriente', 1200.00, '2025-10-30 15:41:32', 0, 1),
(72, 8, 5, 'Ticket', 'Efectivo', 3250.00, '2025-11-04 16:29:53', 0, 1),
(73, 8, 5, 'Ticket', 'Tarjeta', 1000.00, '2025-11-04 16:30:07', 0, 1),
(74, 4, 5, 'Ticket', 'Billetera Virtual', 150.00, '2025-11-04 16:30:27', 0, 1),
(75, 10, 5, 'Ticket', 'Cuenta Corriente', 1500.00, '2025-11-04 16:30:59', 0, 1),
(76, 8, 5, 'Ticket', 'Efectivo', 4300.00, '2025-11-04 16:50:21', 1, 1),
(77, 8, 5, 'Ticket', 'Tarjeta', 2550.00, '2025-11-04 16:51:00', 1, 1),
(78, 8, 5, 'Ticket', 'Billetera Virtual', 900.00, '2025-11-04 16:51:14', 1, 1),
(79, 8, 5, 'Ticket', 'Cuenta Corriente', 5500.00, '2025-11-04 16:51:33', 1, 0),
(80, 10, 5, 'Ticket', 'Cuenta Corriente', 2200.00, '2025-11-05 20:38:42', 0, 0),
(81, 10, 5, 'Ticket', 'Efectivo', 2200.00, '2025-11-05 22:29:33', 0, 1),
(83, 14, 5, 'Ticket', 'Efectivo', 2200.00, '2025-11-06 14:31:36', 0, 1);

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `caja`
--
ALTER TABLE `caja`
  ADD PRIMARY KEY (`idcaja`),
  ADD KEY `idusuarios_idx` (`idusuario`);

--
-- Indices de la tabla `categoria`
--
ALTER TABLE `categoria`
  ADD PRIMARY KEY (`idcategoria`);

--
-- Indices de la tabla `compras`
--
ALTER TABLE `compras`
  ADD PRIMARY KEY (`idcompras`),
  ADD KEY `fk_compras_persona_idx` (`idpersona`),
  ADD KEY `fk_compras_usuarios_idx` (`idusuario`);

--
-- Indices de la tabla `cuenta_corriente`
--
ALTER TABLE `cuenta_corriente`
  ADD PRIMARY KEY (`idcuenta_corriente`),
  ADD KEY `cuenta_corriente_ibfk_1_idx` (`idpersona`);

--
-- Indices de la tabla `detalle_compra`
--
ALTER TABLE `detalle_compra`
  ADD PRIMARY KEY (`iddetalle_compra`),
  ADD KEY `fk_detalle_compra_productos_idx` (`idproducto`),
  ADD KEY `fk_detalle_compra_compras_idx` (`idcompra`);

--
-- Indices de la tabla `detalle_venta`
--
ALTER TABLE `detalle_venta`
  ADD PRIMARY KEY (`iddetalle_venta`),
  ADD KEY `fk_detalle_venta_ventas_idx` (`idventa`),
  ADD KEY `fk_detalle_venta_productos_idx` (`idproducto`);

--
-- Indices de la tabla `pagos_cuenta_corriente`
--
ALTER TABLE `pagos_cuenta_corriente`
  ADD PRIMARY KEY (`idpago`),
  ADD KEY `idcuenta_corriente` (`idcuenta_corriente`);

--
-- Indices de la tabla `persona`
--
ALTER TABLE `persona`
  ADD PRIMARY KEY (`idpersona`),
  ADD UNIQUE KEY `email_UNIQUE` (`email`),
  ADD UNIQUE KEY `nro_documento_UNIQUE` (`nro_documento`);

--
-- Indices de la tabla `productos`
--
ALTER TABLE `productos`
  ADD PRIMARY KEY (`idproductos`),
  ADD KEY `fk_productos_categoria_idx` (`idcategoria`),
  ADD KEY `fk_productos_proveedor_idx` (`idproveedor`);

--
-- Indices de la tabla `retiro`
--
ALTER TABLE `retiro`
  ADD PRIMARY KEY (`idretiro`),
  ADD KEY `fk_retiro_persona_idx` (`idpersona`);

--
-- Indices de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  ADD PRIMARY KEY (`idusuarios`),
  ADD KEY `fk_usuario_persona_idx` (`idpersona`);

--
-- Indices de la tabla `ventas`
--
ALTER TABLE `ventas`
  ADD PRIMARY KEY (`idventas`),
  ADD KEY `fk_ventas_persona_idx` (`idpersona`),
  ADD KEY `fk_ventas_usuarios_idx` (`idusuario`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `caja`
--
ALTER TABLE `caja`
  MODIFY `idcaja` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=34;

--
-- AUTO_INCREMENT de la tabla `categoria`
--
ALTER TABLE `categoria`
  MODIFY `idcategoria` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de la tabla `compras`
--
ALTER TABLE `compras`
  MODIFY `idcompras` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=35;

--
-- AUTO_INCREMENT de la tabla `cuenta_corriente`
--
ALTER TABLE `cuenta_corriente`
  MODIFY `idcuenta_corriente` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT de la tabla `detalle_compra`
--
ALTER TABLE `detalle_compra`
  MODIFY `iddetalle_compra` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=29;

--
-- AUTO_INCREMENT de la tabla `detalle_venta`
--
ALTER TABLE `detalle_venta`
  MODIFY `iddetalle_venta` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=23;

--
-- AUTO_INCREMENT de la tabla `pagos_cuenta_corriente`
--
ALTER TABLE `pagos_cuenta_corriente`
  MODIFY `idpago` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=41;

--
-- AUTO_INCREMENT de la tabla `persona`
--
ALTER TABLE `persona`
  MODIFY `idpersona` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=24;

--
-- AUTO_INCREMENT de la tabla `productos`
--
ALTER TABLE `productos`
  MODIFY `idproductos` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=22;

--
-- AUTO_INCREMENT de la tabla `retiro`
--
ALTER TABLE `retiro`
  MODIFY `idretiro` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  MODIFY `idusuarios` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

--
-- AUTO_INCREMENT de la tabla `ventas`
--
ALTER TABLE `ventas`
  MODIFY `idventas` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=84;

--
-- Restricciones para tablas volcadas
--

--
-- Filtros para la tabla `caja`
--
ALTER TABLE `caja`
  ADD CONSTRAINT `idusuarios` FOREIGN KEY (`idusuario`) REFERENCES `usuarios` (`idusuarios`);

--
-- Filtros para la tabla `compras`
--
ALTER TABLE `compras`
  ADD CONSTRAINT `fk_compras_persona` FOREIGN KEY (`idpersona`) REFERENCES `persona` (`idpersona`),
  ADD CONSTRAINT `fk_compras_usuarios` FOREIGN KEY (`idusuario`) REFERENCES `usuarios` (`idusuarios`);

--
-- Filtros para la tabla `cuenta_corriente`
--
ALTER TABLE `cuenta_corriente`
  ADD CONSTRAINT `cuenta_corriente_ibfk_1` FOREIGN KEY (`idpersona`) REFERENCES `persona` (`idpersona`);

--
-- Filtros para la tabla `detalle_compra`
--
ALTER TABLE `detalle_compra`
  ADD CONSTRAINT `fk_detalle_compra_compras` FOREIGN KEY (`idcompra`) REFERENCES `compras` (`idcompras`),
  ADD CONSTRAINT `fk_detalle_compra_productos` FOREIGN KEY (`idproducto`) REFERENCES `productos` (`idproductos`);

--
-- Filtros para la tabla `detalle_venta`
--
ALTER TABLE `detalle_venta`
  ADD CONSTRAINT `fk_detalle_venta_productos` FOREIGN KEY (`idproducto`) REFERENCES `productos` (`idproductos`),
  ADD CONSTRAINT `fk_detalle_venta_ventas` FOREIGN KEY (`idventa`) REFERENCES `ventas` (`idventas`);

--
-- Filtros para la tabla `pagos_cuenta_corriente`
--
ALTER TABLE `pagos_cuenta_corriente`
  ADD CONSTRAINT `pagos_cuenta_corriente_ibfk_1` FOREIGN KEY (`idcuenta_corriente`) REFERENCES `cuenta_corriente` (`idcuenta_corriente`);

--
-- Filtros para la tabla `productos`
--
ALTER TABLE `productos`
  ADD CONSTRAINT `fk_productos_categoria` FOREIGN KEY (`idcategoria`) REFERENCES `categoria` (`idcategoria`),
  ADD CONSTRAINT `fk_productos_proveedor` FOREIGN KEY (`idproveedor`) REFERENCES `persona` (`idpersona`);

--
-- Filtros para la tabla `retiro`
--
ALTER TABLE `retiro`
  ADD CONSTRAINT `fk_retiro_persona` FOREIGN KEY (`idpersona`) REFERENCES `persona` (`idpersona`);

--
-- Filtros para la tabla `usuarios`
--
ALTER TABLE `usuarios`
  ADD CONSTRAINT `fk_usuario_persona` FOREIGN KEY (`idpersona`) REFERENCES `persona` (`idpersona`);

--
-- Filtros para la tabla `ventas`
--
ALTER TABLE `ventas`
  ADD CONSTRAINT `fk_ventas_persona` FOREIGN KEY (`idpersona`) REFERENCES `persona` (`idpersona`),
  ADD CONSTRAINT `fk_ventas_usuarios` FOREIGN KEY (`idusuario`) REFERENCES `usuarios` (`idusuarios`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
