-- Initial Phase 1 product and warranty tables and routines.
-- Shared status code and message master for stored procedure result cursors.
CREATE TABLE IF NOT EXISTS status_mst (
    status_key text PRIMARY KEY,
    status_code integer NOT NULL,
    msg text NOT NULL
);
INSERT INTO status_mst (status_key, status_code, msg) VALUES
    ('sp_get_product_models__product_models_loaded', 200, 'Product models loaded.'),
    ('sp_get_warranty_policies__warranty_policies_loaded', 200, 'Warranty policies loaded.'),
    ('sp_register_product__purchase_date_cannot_be_in_the_future', 400, 'Purchase date cannot be in the future.'),
    ('sp_register_product__customer_account_was_not_found', 404, 'Customer account was not found.'),
    ('sp_register_product__choose_an_active_product_model_and_matching_warranty_policy', 400, 'Choose an active product model and matching warranty policy.'),
    ('sp_register_product__product_registered', 201, 'Product registered.'),
    ('sp_register_product__that_serial_number_is_already_registered', 409, 'That serial number is already registered.'),
    ('sp_register_customer__customer_account_created', 201, 'Customer account created.'),
    ('sp_register_customer__an_account_with_this_email_already_exists', 409, 'An account with this email already exists.'),
    ('sp_get_user_by_email__account_found', 200, 'Account found.'),
    ('sp_get_user_by_email__account_was_not_found', 404, 'Account was not found.'),
    ('sp_get_customer_products__registered_products_loaded', 200, 'Registered products loaded.'),
    ('sp_create_repair_request__product_was_not_found_for_this_customer', 404, 'Product was not found for this customer.'),
    ('sp_create_repair_request__repair_request_created', 201, 'Repair request created.'),
    ('sp_get_customer_repairs__repair_requests_loaded', 200, 'Repair requests loaded.'),
    ('sp_assign_repair__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_assign_repair__choose_an_active_technician_assigned_to_a_service_centre', 400, 'Choose an active technician assigned to a service centre.'),
    ('sp_assign_repair__repair_request_was_not_found', 404, 'Repair request was not found.'),
    ('sp_assign_repair__technician_assigned', 200, 'Technician assigned.'),
    ('sp_get_technician_queue__technician_queue_loaded', 200, 'Technician queue loaded.'),
    ('sp_save_repair_diagnosis__assigned_repair_request_was_not_found', 404, 'Assigned repair request was not found.'),
    ('sp_save_repair_diagnosis__diagnosis_can_only_be_saved_for_an_assigned_request', 409, 'Diagnosis can only be saved for an assigned request.'),
    ('sp_save_repair_diagnosis__diagnosis_saved', 200, 'Diagnosis saved.'),
    ('sp_submit_repair_estimate__a_diagnosed_repair_assigned_to_this_technician_is_required', 409, 'A diagnosed repair assigned to this technician is required.'),
    ('sp_submit_repair_estimate__an_estimate_is_only_required_for_out_of_warranty_repairs', 409, 'An estimate is only required for out-of-warranty repairs.'),
    ('sp_submit_repair_estimate__estimate_submitted_for_customer_approval', 201, 'Estimate submitted for customer approval.'),
    ('sp_respond_to_repair_estimate__pending_estimate_was_not_found_for_this_customer', 404, 'Pending estimate was not found for this customer.'),
    ('sp_respond_to_repair_estimate__estimate_decision_saved', 200, 'Estimate decision saved.'),
    ('sp_start_in_warranty_repair__only_diagnosed_in_warranty_repairs_can_start_without_an_accepted_estimate', 409, 'Only diagnosed in-warranty repairs can start without an accepted estimate.'),
    ('sp_start_in_warranty_repair__repair_started', 200, 'Repair started.'),
    ('sp_complete_repair__repair_must_be_in_progress_and_include_a_completion_summary', 409, 'Repair must be in progress and include a completion summary.'),
    ('sp_complete_repair__repair_completed', 200, 'Repair completed.'),
    ('sp_record_repair_part__parts_can_only_be_recorded_for_an_assigned_repair_in_progress', 409, 'Parts can only be recorded for an assigned repair in progress.'),
    ('sp_record_repair_part__part_use_recorded', 201, 'Part use recorded.'),
    ('sp_get_repair_history__repair_request_was_not_found_for_this_user', 404, 'Repair request was not found for this user.'),
    ('sp_get_repair_history__repair_history_loaded', 200, 'Repair history loaded.'),
    ('sp_bootstrap_admin__an_admin_account_has_already_been_created', 409, 'An admin account has already been created.'),
    ('sp_bootstrap_admin__initial_admin_account_created', 201, 'Initial admin account created.'),
    ('sp_bootstrap_admin__that_email_is_already_registered', 409, 'That email is already registered.'),
    ('sp_register_technician__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_register_technician__active_service_centre_was_not_found', 404, 'Active service centre was not found.'),
    ('sp_register_technician__technician_account_created', 201, 'Technician account created.'),
    ('sp_register_technician__that_email_is_already_registered', 409, 'That email is already registered.'),
    ('sp_get_active_technicians__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_get_active_technicians__technicians_loaded', 200, 'Technicians loaded.'),
    ('sp_get_admin_dashboard__dashboard_loaded', 200, 'Dashboard loaded.'),
    ('sp_create_product_model__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_create_product_model__product_model_created', 201, 'Product model created.'),
    ('sp_create_product_model__that_model_number_is_already_registered', 409, 'That model number is already registered.'),
    ('sp_create_warranty_policy__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_create_warranty_policy__active_product_model_was_not_found', 404, 'Active product model was not found.'),
    ('sp_create_warranty_policy__warranty_policy_created', 201, 'Warranty policy created.'),
    ('sp_get_service_centres__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_get_service_centres__service_centres_loaded', 200, 'Service centres loaded.'),
    ('sp_create_service_centre__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_create_service_centre__service_centre_created', 201, 'Service centre created.'),
    ('sp_assign_repair__technician_is_already_assigned', 200, 'Technician is already assigned.'),
    ('sp_assign_repair__this_repair_can_no_longer_be_assigned_at_its_current_status', 409, 'This repair can no longer be assigned at its current status.')
ON CONFLICT (status_key) DO UPDATE
SET status_code = EXCLUDED.status_code, msg = EXCLUDED.msg;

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
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_product_models__product_models_loaded';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_warranty_policies(IN p_product_model_id uuid, INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    OPEN p_Data FOR SELECT id, product_model_id, name, duration_in_months, is_active
        FROM warranty_policies WHERE product_model_id = p_product_model_id AND is_active ORDER BY duration_in_months;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_warranty_policies__warranty_policies_loaded';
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
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_product__purchase_date_cannot_be_in_the_future';
        RETURN;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = p_customer_id AND role = 'CUSTOMER' AND is_active) THEN
        OPEN p_Data FOR SELECT id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date FROM registered_products WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_product__customer_account_was_not_found';
        RETURN;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM product_models WHERE id = p_product_model_id AND is_active)
       OR NOT EXISTS (SELECT 1 FROM warranty_policies WHERE id = p_warranty_policy_id AND product_model_id = p_product_model_id AND is_active) THEN
        OPEN p_Data FOR SELECT id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date FROM registered_products WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_product__choose_an_active_product_model_and_matching_warranty_policy';
        RETURN;
    END IF;
    INSERT INTO registered_products(id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date)
    VALUES (v_product_id, p_customer_id, p_product_model_id, p_warranty_policy_id, btrim(p_serial_number), p_purchase_date);
    OPEN p_Data FOR SELECT id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date FROM registered_products WHERE id = v_product_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_product__product_registered';
EXCEPTION WHEN unique_violation THEN
    OPEN p_Data FOR SELECT id, customer_id, product_model_id, warranty_policy_id, serial_number, purchase_date FROM registered_products WHERE false;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_product__that_serial_number_is_already_registered';
END;
$$;

