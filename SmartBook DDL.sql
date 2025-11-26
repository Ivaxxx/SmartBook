CREATE DATABASE IF NOT EXISTS smartbook_cdi CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE smartbook_cdi;

-- Tabla CLIENTES
CREATE TABLE clientes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    identificacion VARCHAR(20) NOT NULL UNIQUE,
    nombres VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    celular VARCHAR(15) NOT NULL UNIQUE,
    fecha_nacimiento DATE NOT NULL,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_ultima_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Tabla USUARIOS
CREATE TABLE usuarios (
    id INT AUTO_INCREMENT PRIMARY KEY,
    identificacion VARCHAR(20) NOT NULL UNIQUE,
    nombres VARCHAR(100) NOT NULL,
    correo_institucional VARCHAR(100) NOT NULL UNIQUE,
    contrasena VARCHAR(255) NOT NULL,
    rol ENUM('Admin', 'Vendedor') NOT NULL,
    cuenta_confirmada BOOLEAN DEFAULT FALSE,
    token_expiracion DATETIME NULL,
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Tabla LIBROS
CREATE TABLE libros (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL,
    nivel VARCHAR(50) NOT NULL,
    tipo VARCHAR(50) NOT NULL,
    editorial VARCHAR(100) NOT NULL,
    edicion VARCHAR(50) NOT NULL,
    stock INT DEFAULT 0 NOT NULL,
    CONSTRAINT uq_libro_completo UNIQUE (nombre, nivel, tipo, editorial, edicion)
) ENGINE=InnoDB;

-- Tabla LOTES_INGRESO
CREATE TABLE lotes_ingreso (
    id INT AUTO_INCREMENT PRIMARY KEY,
    codigo_lote VARCHAR(10) NOT NULL UNIQUE,
    libro_id INT NOT NULL,
    usuario_id INT NOT NULL,
    unidades_ingresadas INT NOT NULL,
    stock_actual INT NOT NULL,
    valor_compra DECIMAL(10,2) NOT NULL,
    valor_venta_publico DECIMAL(10,2) NOT NULL,
    fecha_ingreso TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_lote_libro FOREIGN KEY (libro_id) REFERENCES libros(id) 
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_lote_usuario FOREIGN KEY (usuario_id) REFERENCES usuarios(id) 
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- Tabla VENTAS
CREATE TABLE ventas (
    id INT AUTO_INCREMENT PRIMARY KEY,
    cliente_id INT NOT NULL,
    usuario_id INT NOT NULL,
    numero_recibo_pago VARCHAR(50) NOT NULL,
    fecha_venta TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    total DECIMAL(10,2) NOT NULL,
    CONSTRAINT fk_venta_cliente FOREIGN KEY (cliente_id) REFERENCES clientes(id) 
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_venta_usuario FOREIGN KEY (usuario_id) REFERENCES usuarios(id) 
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- Tabla DETALLE_VENTAS
CREATE TABLE detalle_ventas (
    id INT AUTO_INCREMENT PRIMARY KEY,
    venta_id INT NOT NULL,
    lote_id INT NOT NULL,
    cantidad INT NOT NULL,
    precio_unitario DECIMAL(10,2) NOT NULL,
    subtotal DECIMAL(10,2) NOT NULL,
    CONSTRAINT fk_detalle_venta FOREIGN KEY (venta_id) REFERENCES ventas(id) 
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_detalle_lote FOREIGN KEY (lote_id) REFERENCES lotes_ingreso(id) 
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- Indices adicionales para optimizacion
CREATE INDEX idx_cliente_identificacion ON clientes(identificacion);
CREATE INDEX idx_usuario_correo ON usuarios(correo_institucional);
CREATE INDEX idx_libro_nombre ON libros(nombre);
CREATE INDEX idx_lote_codigo ON lotes_ingreso(codigo_lote);
CREATE INDEX idx_lote_libro ON lotes_ingreso(libro_id);
CREATE INDEX idx_venta_fecha ON ventas(fecha_venta);
CREATE INDEX idx_venta_cliente ON ventas(cliente_id);
CREATE INDEX idx_detalle_venta ON detalle_ventas(venta_id);
CREATE INDEX idx_detalle_lote ON detalle_ventas(lote_id);
