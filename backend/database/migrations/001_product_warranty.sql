-- Initial Phase 1 product and warranty tables and routines.
CREATE TABLE users (
    id uuid PRIMARY KEY,
    email varchar(320) NOT NULL UNIQUE,
    display_name varchar(160) NOT NULL,
    password_hash text NOT NULL,
    role varchar(32) NOT NULL CHECK (role IN ('CUSTOMER','TECHNICIAN','MANUFACTURER_ADMIN')),
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now()
);
CREATE TABLE product_models (
    id uuid PRIMARY KEY,
    name varchar(160) NOT NULL,
    manufacturer varchar(160) NOT NULL,
    model_number varchar(100) NOT NULL UNIQUE,
    is_active boolean NOT NULL DEFAULT true
);
CREATE TABLE warranty_policies (
    id uuid PRIMARY KEY,
    product_model_id uuid NOT NULL REFERENCES product_models(id),
    name varchar(160) NOT NULL,
    duration_in_months integer NOT NULL CHECK (duration_in_months > 0),
    is_active boolean NOT NULL DEFAULT true
);
CREATE TABLE registered_products (
    id uuid PRIMARY KEY,
    customer_id uuid NOT NULL REFERENCES users(id),
    product_model_id uuid NOT NULL REFERENCES product_models(id),
    warranty_policy_id uuid NOT NULL REFERENCES warranty_policies(id),
    serial_number varchar(160) NOT NULL UNIQUE CHECK (btrim(serial_number) <> ''),
    purchase_date date NOT NULL CHECK (purchase_date <= CURRENT_DATE),
    invoice_file_key text,
    registered_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_registered_products_customer ON registered_products(customer_id);
CREATE INDEX ix_warranty_policies_model ON warranty_policies(product_model_id, is_active);


-- Small starter catalogue for the first UI slice.
INSERT INTO product_models(id, name, manufacturer, model_number) VALUES
('10000000-0000-4000-8000-000000000001', 'Air Fryer 5L', 'WarrantyCare Demo', 'WC-AF-500'),
('10000000-0000-4000-8000-000000000002', 'Refrigerator 300L', 'WarrantyCare Demo', 'WC-RF-300')
ON CONFLICT (model_number) DO NOTHING;
INSERT INTO warranty_policies(id, product_model_id, name, duration_in_months)
SELECT '20000000-0000-4000-8000-000000000001', id, 'Standard 12 Month Warranty', 12 FROM product_models WHERE model_number = 'WC-AF-500'
ON CONFLICT (id) DO NOTHING;
INSERT INTO warranty_policies(id, product_model_id, name, duration_in_months)
SELECT '20000000-0000-4000-8000-000000000002', id, 'Standard 24 Month Warranty', 24 FROM product_models WHERE model_number = 'WC-RF-300'
ON CONFLICT (id) DO NOTHING;
CREATE OR REPLACE PROCEDURE sp_get_product_models(INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    OPEN p_Data FOR SELECT id, name, manufacturer, model_number, is_active FROM product_models WHERE is_active ORDER BY manufacturer, name;
    OPEN p_Status FOR SELECT 200::integer AS status_code, 'Product models loaded.'::text AS message;
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_warranty_policies(IN p_product_model_id uuid, INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    OPEN p_Data FOR SELECT id, product_model_id, name, duration_in_months, is_active
        FROM warranty_policies WHERE product_model_id = p_product_model_id AND is_active ORDER BY duration_in_months;
    OPEN p_Status FOR SELECT 200::integer AS status_code, 'Warranty policies loaded.'::text AS message;
END;
$$;

CREATE OR REPLACE PROCEDURE sp_register_product(
    IN p_customer_id uuid, IN p_product_model_id uuid, IN p_warranty_policy_id uuid,
    IN p_serial_number varchar, IN p_purchase_date date,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_product_id uuid := gen_random_uuid();
BEGIN
    IF p_purchase_date > CURRENT_DATE THEN
        OPEN p_Data FOR SELECT id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date FROM registered_products WHERE false;
        OPEN p_Status FOR SELECT 400::integer AS status_code, 'Purchase date cannot be in the future.'::text AS message;
        RETURN;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = p_customer_id AND role = 'CUSTOMER' AND is_active) THEN
        OPEN p_Data FOR SELECT id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date FROM registered_products WHERE false;
        OPEN p_Status FOR SELECT 404::integer AS status_code, 'Customer account was not found.'::text AS message;
        RETURN;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM product_models WHERE id = p_product_model_id AND is_active)
       OR NOT EXISTS (SELECT 1 FROM warranty_policies WHERE id = p_warranty_policy_id AND product_model_id = p_product_model_id AND is_active) THEN
        OPEN p_Data FOR SELECT id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date FROM registered_products WHERE false;
        OPEN p_Status FOR SELECT 400::integer AS status_code, 'Choose an active product model and matching warranty policy.'::text AS message;
        RETURN;
    END IF;
    INSERT INTO registered_products(id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date)
    VALUES (v_product_id, p_customer_id, p_product_model_id, p_warranty_policy_id, btrim(p_serial_number), p_purchase_date);
    OPEN p_Data FOR SELECT id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date FROM registered_products WHERE id = v_product_id;
    OPEN p_Status FOR SELECT 201::integer AS status_code, 'Product registered.'::text AS message;
EXCEPTION WHEN unique_violation THEN
    OPEN p_Data FOR SELECT id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date FROM registered_products WHERE false;
    OPEN p_Status FOR SELECT 409::integer AS status_code, 'That serial number is already registered.'::text AS message;
END;
$$;

