-- ============================================================
-- HappyShop - PostgreSQL Database Init Script
-- ============================================================
SET client_encoding = 'UTF8';

-- Drop existing objects if re-running
DROP TRIGGER IF EXISTS trg_orders_restore_stock      ON orders;
DROP TRIGGER IF EXISTS trg_order_items_deduct_stock  ON order_items;
DROP TRIGGER IF EXISTS trg_orders_update_sales       ON orders;
DROP TRIGGER IF EXISTS trg_orders_updated_at         ON orders;
DROP TRIGGER IF EXISTS trg_cart_items_updated_at     ON cart_items;
DROP TRIGGER IF EXISTS trg_products_updated_at       ON products;
DROP TRIGGER IF EXISTS trg_users_updated_at          ON users;
DROP TRIGGER IF EXISTS trg_categories_updated_at     ON categories;

DROP FUNCTION IF EXISTS fn_restore_stock();
DROP FUNCTION IF EXISTS fn_deduct_stock();
DROP FUNCTION IF EXISTS fn_update_sales_count();
DROP FUNCTION IF EXISTS fn_update_timestamp();

DROP TABLE IF EXISTS order_items CASCADE;
DROP TABLE IF EXISTS orders      CASCADE;
DROP TABLE IF EXISTS cart_items   CASCADE;
DROP TABLE IF EXISTS products     CASCADE;
DROP TABLE IF EXISTS users        CASCADE;
DROP TABLE IF EXISTS categories   CASCADE;

-- ============================================================
-- 1. categories
-- ============================================================
CREATE TABLE categories (
    id            BIGSERIAL    PRIMARY KEY,
    name          VARCHAR(100) NOT NULL,
    description   TEXT,
    parent_id     BIGINT       REFERENCES categories(id) ON DELETE SET NULL,
    sort_order    INT          NOT NULL DEFAULT 0,
    is_active     BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_categories_parent_id  ON categories(parent_id);
CREATE INDEX idx_categories_is_active  ON categories(is_active);
CREATE INDEX idx_categories_sort_order ON categories(sort_order);

COMMENT ON TABLE  categories            IS 'Product categories, supports tree structure';
COMMENT ON COLUMN categories.parent_id  IS 'Parent category ID, NULL = top level';
COMMENT ON COLUMN categories.sort_order IS 'Sort weight, lower = higher priority';

-- ============================================================
-- 2. users
-- ============================================================
CREATE TABLE users (
    id            BIGSERIAL    PRIMARY KEY,
    username      VARCHAR(50)  NOT NULL UNIQUE,
    email         VARCHAR(255) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    nickname      VARCHAR(100),
    phone         VARCHAR(20),
    avatar_url    VARCHAR(500),
    role          VARCHAR(20)  NOT NULL DEFAULT 'user'
                               CHECK (role IN ('user', 'admin')),
    is_active     BOOLEAN      NOT NULL DEFAULT TRUE,
    last_login_at TIMESTAMPTZ,
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_users_email     ON users(email);
CREATE INDEX idx_users_role      ON users(role);
CREATE INDEX idx_users_is_active ON users(is_active);

COMMENT ON TABLE  users               IS 'User accounts';
COMMENT ON COLUMN users.password_hash IS 'BCrypt hashed password';
COMMENT ON COLUMN users.role          IS 'Role: user / admin';

-- ============================================================
-- 3. products
-- ============================================================
CREATE TABLE products (
    id            BIGSERIAL      PRIMARY KEY,
    category_id   BIGINT         NOT NULL REFERENCES categories(id) ON DELETE RESTRICT,
    name          VARCHAR(200)   NOT NULL,
    description   TEXT,
    price         DECIMAL(12, 2) NOT NULL CHECK (price >= 0),
    stock         INT            NOT NULL DEFAULT 0 CHECK (stock >= 0),
    image_url     VARCHAR(500),
    images        JSONB          NOT NULL DEFAULT '[]'::JSONB,
    tags          VARCHAR(50)[]  DEFAULT '{}',
    status        VARCHAR(20)    NOT NULL DEFAULT 'active'
                                 CHECK (status IN ('active', 'inactive', 'deleted')),
    sales_count   INT            NOT NULL DEFAULT 0,
    created_at    TIMESTAMPTZ    NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_products_category_id ON products(category_id);
CREATE INDEX idx_products_status      ON products(status);
CREATE INDEX idx_products_price       ON products(price);
CREATE INDEX idx_products_sales_count ON products(sales_count DESC);
CREATE INDEX idx_products_created_at  ON products(created_at DESC);
CREATE INDEX idx_products_tags        ON products USING GIN(tags);
CREATE INDEX idx_products_name_search ON products USING GIN(to_tsvector('simple', name));

COMMENT ON TABLE  products             IS 'Product catalog';
COMMENT ON COLUMN products.images      IS 'Product image list (JSON array)';
COMMENT ON COLUMN products.tags        IS 'Product tags array';
COMMENT ON COLUMN products.sales_count IS 'Total sold count (maintained by trigger)';

-- ============================================================
-- 4. cart_items
-- ============================================================
CREATE TABLE cart_items (
    id          BIGSERIAL   PRIMARY KEY,
    user_id     BIGINT      NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    product_id  BIGINT      NOT NULL REFERENCES products(id) ON DELETE CASCADE,
    quantity    INT         NOT NULL DEFAULT 1 CHECK (quantity > 0),
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    UNIQUE(user_id, product_id)
);

CREATE INDEX idx_cart_items_user_id    ON cart_items(user_id);
CREATE INDEX idx_cart_items_product_id ON cart_items(product_id);

COMMENT ON TABLE cart_items IS 'Shopping cart, one row per user-product pair';

-- ============================================================
-- 5. orders
-- ============================================================
CREATE TABLE orders (
    id              BIGSERIAL      PRIMARY KEY,
    order_no        VARCHAR(32)    NOT NULL UNIQUE,
    user_id         BIGINT         NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    status          VARCHAR(20)    NOT NULL DEFAULT 'pending'
                                   CHECK (status IN ('pending', 'paid', 'shipping', 'completed', 'cancelled')),
    total_amount    DECIMAL(12, 2) NOT NULL CHECK (total_amount >= 0),
    shipping_name   VARCHAR(100),
    shipping_phone  VARCHAR(20),
    shipping_address TEXT,
    remark          TEXT,
    paid_at         TIMESTAMPTZ,
    shipped_at      TIMESTAMPTZ,
    completed_at    TIMESTAMPTZ,
    cancelled_at    TIMESTAMPTZ,
    created_at      TIMESTAMPTZ    NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_orders_user_id    ON orders(user_id);
CREATE INDEX idx_orders_order_no   ON orders(order_no);
CREATE INDEX idx_orders_status     ON orders(status);
CREATE INDEX idx_orders_created_at ON orders(created_at DESC);

COMMENT ON TABLE  orders          IS 'Order header';
COMMENT ON COLUMN orders.order_no IS 'Order number: HS + timestamp + random';
COMMENT ON COLUMN orders.status   IS 'pending > paid > shipping > completed | cancelled';

-- ============================================================
-- 6. order_items
-- ============================================================
CREATE TABLE order_items (
    id             BIGSERIAL      PRIMARY KEY,
    order_id       BIGINT         NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id     BIGINT         NOT NULL REFERENCES products(id) ON DELETE RESTRICT,
    product_name   VARCHAR(200)   NOT NULL,
    product_image  VARCHAR(500),
    price          DECIMAL(12, 2) NOT NULL CHECK (price >= 0),
    quantity       INT            NOT NULL CHECK (quantity > 0),
    subtotal       DECIMAL(12, 2) NOT NULL CHECK (subtotal >= 0),
    created_at     TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_order_items_order_id   ON order_items(order_id);
CREATE INDEX idx_order_items_product_id ON order_items(product_id);

COMMENT ON TABLE  order_items              IS 'Order line items (product snapshot)';
COMMENT ON COLUMN order_items.product_name IS 'Product name at time of order';
COMMENT ON COLUMN order_items.price        IS 'Unit price at time of order';
COMMENT ON COLUMN order_items.subtotal     IS 'Line total = price * quantity';

-- ============================================================
-- 7. Trigger: auto-update updated_at
-- ============================================================
CREATE OR REPLACE FUNCTION fn_update_timestamp()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_categories_updated_at
    BEFORE UPDATE ON categories
    FOR EACH ROW EXECUTE FUNCTION fn_update_timestamp();

CREATE TRIGGER trg_users_updated_at
    BEFORE UPDATE ON users
    FOR EACH ROW EXECUTE FUNCTION fn_update_timestamp();

CREATE TRIGGER trg_products_updated_at
    BEFORE UPDATE ON products
    FOR EACH ROW EXECUTE FUNCTION fn_update_timestamp();

CREATE TRIGGER trg_cart_items_updated_at
    BEFORE UPDATE ON cart_items
    FOR EACH ROW EXECUTE FUNCTION fn_update_timestamp();

CREATE TRIGGER trg_orders_updated_at
    BEFORE UPDATE ON orders
    FOR EACH ROW EXECUTE FUNCTION fn_update_timestamp();

-- ============================================================
-- 8. Trigger: update sales_count when order completed
-- ============================================================
CREATE OR REPLACE FUNCTION fn_update_sales_count()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.status = 'completed' AND OLD.status <> 'completed' THEN
        UPDATE products p
        SET sales_count = sales_count + oi.quantity
        FROM order_items oi
        WHERE oi.order_id = NEW.id
          AND oi.product_id = p.id;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_orders_update_sales
    AFTER UPDATE ON orders
    FOR EACH ROW
    WHEN (NEW.status = 'completed' AND OLD.status IS DISTINCT FROM 'completed')
    EXECUTE FUNCTION fn_update_sales_count();

-- ============================================================
-- 9. Trigger: deduct stock on order_item insert
-- ============================================================
CREATE OR REPLACE FUNCTION fn_deduct_stock()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE products
    SET stock = stock - NEW.quantity
    WHERE id = NEW.product_id
      AND stock >= NEW.quantity;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Product ID=% insufficient stock, requested: %', NEW.product_id, NEW.quantity;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_order_items_deduct_stock
    AFTER INSERT ON order_items
    FOR EACH ROW EXECUTE FUNCTION fn_deduct_stock();

-- ============================================================
-- 10. Trigger: restore stock when order cancelled
-- ============================================================
CREATE OR REPLACE FUNCTION fn_restore_stock()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.status = 'cancelled' AND OLD.status <> 'cancelled' THEN
        UPDATE products p
        SET stock = stock + oi.quantity
        FROM order_items oi
        WHERE oi.order_id = NEW.id
          AND oi.product_id = p.id;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_orders_restore_stock
    AFTER UPDATE ON orders
    FOR EACH ROW
    WHEN (NEW.status = 'cancelled' AND OLD.status IS DISTINCT FROM 'cancelled')
    EXECUTE FUNCTION fn_restore_stock();
