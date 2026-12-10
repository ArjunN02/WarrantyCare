-- Create/refresh status_mst and update existing stored procedures to read status data from it.
BEGIN;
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

CREATE OR REPLACE PROCEDURE sp_register_customer(
    IN p_email varchar, IN p_display_name varchar, IN p_password_hash text,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_id uuid := gen_random_uuid();
BEGIN
    INSERT INTO users(id,email,display_name,password_hash,role)
    VALUES(v_id,lower(btrim(p_email)),btrim(p_display_name),p_password_hash,'CUSTOMER');
    OPEN p_Data FOR SELECT id,email,display_name,password_hash,role,is_active FROM users WHERE id=v_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_customer__customer_account_created';
EXCEPTION WHEN unique_violation THEN
    OPEN p_Data FOR SELECT id,email,display_name,password_hash,role,is_active FROM users WHERE false;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_customer__an_account_with_this_email_already_exists';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_user_by_email(
    IN p_email varchar, INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    OPEN p_Data FOR SELECT id,email,display_name,password_hash,role,is_active FROM users WHERE lower(email)=lower(btrim(p_email));
    IF EXISTS(SELECT 1 FROM users WHERE lower(email)=lower(btrim(p_email))) THEN
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_user_by_email__account_found';
    ELSE
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_user_by_email__account_was_not_found';
    END IF;
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_customer_products(
    IN p_customer_id uuid, INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    OPEN p_Data FOR
        SELECT rp.id,pm.id AS product_model_id,pm.name AS product_name,pm.manufacturer,pm.model_number,
               rp.serial_number,rp.purchase_date,
               (rp.purchase_date + make_interval(months => wp.duration_in_months))::date AS warranty_end_date,
               CURRENT_DATE <= (rp.purchase_date + make_interval(months => wp.duration_in_months))::date AS is_under_warranty
        FROM registered_products rp
        JOIN product_models pm ON pm.id=rp.product_model_id
        JOIN warranty_policies wp ON wp.id=rp.warranty_policy_id
        WHERE rp.customer_id=p_customer_id ORDER BY rp.registered_at DESC;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_customer_products__registered_products_loaded';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_create_repair_request(
    IN p_customer_id uuid, IN p_registered_product_id uuid, IN p_issue_description text, IN p_issue_category varchar,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_id uuid := gen_random_uuid();
BEGIN
    IF NOT EXISTS(SELECT 1 FROM registered_products WHERE id=p_registered_product_id AND customer_id=p_customer_id) THEN
        OPEN p_Data FOR SELECT id,customer_id,registered_product_id,issue_description,issue_category,status,created_at FROM repair_requests WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_repair_request__product_was_not_found_for_this_customer'; RETURN;
    END IF;
    INSERT INTO repair_requests(id,customer_id,registered_product_id,issue_description,issue_category)
    VALUES(v_id,p_customer_id,p_registered_product_id,btrim(p_issue_description),btrim(p_issue_category));
    INSERT INTO repair_status_history(repair_request_id,previous_status,next_status,changed_by,note)
    VALUES(v_id,NULL,'SUBMITTED',p_customer_id,'Repair request submitted.');
    OPEN p_Data FOR SELECT id,customer_id,registered_product_id,issue_description,issue_category,status,created_at FROM repair_requests WHERE id=v_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_repair_request__repair_request_created';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_customer_repairs(
    IN p_customer_id uuid, INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    OPEN p_Data FOR SELECT rr.id,rr.registered_product_id,pm.name AS product_name,rr.issue_description,rr.issue_category,
        rr.status,rr.created_at,rr.updated_at,rr.assigned_technician_id,re.id AS estimate_id,
        re.labour_amount AS estimate_labour_amount,re.currency AS estimate_currency,re.decision AS estimate_decision,
        sr.summary AS service_report_summary,sr.completed_at
        FROM repair_requests rr JOIN registered_products rp ON rp.id=rr.registered_product_id
        JOIN product_models pm ON pm.id=rp.product_model_id LEFT JOIN repair_estimates re ON re.repair_request_id=rr.id
        LEFT JOIN service_reports sr ON sr.repair_request_id=rr.id
        WHERE rr.customer_id=p_customer_id ORDER BY rr.created_at DESC;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_customer_repairs__repair_requests_loaded';
END;
$$;

CREATE OR REPLACE PROCEDURE public.sp_assign_repair(
    IN p_repair_request_id uuid,
    IN p_admin_id uuid,
    IN p_technician_id uuid,
    INOUT p_data refcursor,
    INOUT p_status refcursor)
LANGUAGE plpgsql
AS $$
DECLARE
    v_old_status varchar(40);
    v_old_technician_id uuid;
    v_service_centre_id uuid;
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM users
        WHERE id = p_admin_id AND role = 'MANUFACTURER_ADMIN' AND is_active
    ) THEN
        OPEN p_data FOR SELECT id, status, assigned_technician_id, assigned_service_centre_id
            FROM repair_requests WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_assign_repair__manufacturer_admin_role_is_required';
        RETURN;
    END IF;

    SELECT service_centre_id INTO v_service_centre_id
    FROM users
    WHERE id = p_technician_id AND role = 'TECHNICIAN' AND is_active;

    IF v_service_centre_id IS NULL THEN
        OPEN p_data FOR SELECT id, status, assigned_technician_id, assigned_service_centre_id
            FROM repair_requests WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_assign_repair__choose_an_active_technician_assigned_to_a_service_centre';
        RETURN;
    END IF;

    SELECT status, assigned_technician_id
    INTO v_old_status, v_old_technician_id
    FROM repair_requests
    WHERE id = p_repair_request_id
    FOR UPDATE;

    IF v_old_status IS NULL THEN
        OPEN p_data FOR SELECT id, status, assigned_technician_id, assigned_service_centre_id
            FROM repair_requests WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_assign_repair__repair_request_was_not_found';
        RETURN;
    END IF;

    IF v_old_status = 'ASSIGNED' AND v_old_technician_id = p_technician_id THEN
        OPEN p_data FOR SELECT id, status, assigned_technician_id, assigned_service_centre_id
            FROM repair_requests WHERE id = p_repair_request_id;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_assign_repair__technician_is_already_assigned';
        RETURN;
    END IF;

    IF v_old_status NOT IN ('SUBMITTED', 'ASSIGNED') THEN
        OPEN p_data FOR SELECT id, status, assigned_technician_id, assigned_service_centre_id
            FROM repair_requests WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_assign_repair__this_repair_can_no_longer_be_assigned_at_its_current_status';
        RETURN;
    END IF;

    UPDATE repair_requests
    SET assigned_technician_id = p_technician_id,
        assigned_service_centre_id = v_service_centre_id,
        status = 'ASSIGNED',
        updated_at = now()
    WHERE id = p_repair_request_id;

    INSERT INTO repair_status_history(repair_request_id, previous_status, next_status, changed_by, note)
    VALUES (p_repair_request_id, v_old_status, 'ASSIGNED', p_admin_id,
        CASE WHEN v_old_status = 'ASSIGNED' THEN 'Technician reassigned.' ELSE 'Technician assigned.' END);

    OPEN p_data FOR SELECT id, status, assigned_technician_id, assigned_service_centre_id
        FROM repair_requests WHERE id = p_repair_request_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_assign_repair__technician_assigned';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_technician_queue(
    IN p_technician_id uuid, INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    OPEN p_Data FOR SELECT rr.id,rr.registered_product_id,pm.name AS product_name,rr.issue_description,rr.issue_category,
        rr.status,rr.created_at,rr.updated_at FROM repair_requests rr
        JOIN registered_products rp ON rp.id=rr.registered_product_id JOIN product_models pm ON pm.id=rp.product_model_id
        WHERE rr.assigned_technician_id=p_technician_id ORDER BY rr.updated_at;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_technician_queue__technician_queue_loaded';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_save_repair_diagnosis(
    IN p_repair_request_id uuid, IN p_technician_id uuid, IN p_fault varchar, IN p_findings text, IN p_recommended_action text,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_status varchar(40); v_diag_id uuid := gen_random_uuid();
BEGIN
    SELECT status INTO v_status FROM repair_requests WHERE id=p_repair_request_id AND assigned_technician_id=p_technician_id;
    IF v_status IS NULL THEN
        OPEN p_Data FOR SELECT id,repair_request_id,fault,findings,recommended_action,created_at FROM repair_diagnoses WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_save_repair_diagnosis__assigned_repair_request_was_not_found'; RETURN;
    END IF;
    IF v_status <> 'ASSIGNED' THEN
        OPEN p_Data FOR SELECT id,repair_request_id,fault,findings,recommended_action,created_at FROM repair_diagnoses WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_save_repair_diagnosis__diagnosis_can_only_be_saved_for_an_assigned_request'; RETURN;
    END IF;
    INSERT INTO repair_diagnoses(id,repair_request_id,fault,findings,recommended_action,created_by)
    VALUES(v_diag_id,p_repair_request_id,btrim(p_fault),btrim(p_findings),btrim(p_recommended_action),p_technician_id);
    UPDATE repair_requests SET status='DIAGNOSED',updated_at=now() WHERE id=p_repair_request_id;
    INSERT INTO repair_status_history(repair_request_id,previous_status,next_status,changed_by,note)
    VALUES(p_repair_request_id,'ASSIGNED','DIAGNOSED',p_technician_id,'Diagnosis recorded.');
    OPEN p_Data FOR SELECT id,repair_request_id,fault,findings,recommended_action,created_at FROM repair_diagnoses WHERE id=v_diag_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_save_repair_diagnosis__diagnosis_saved';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_submit_repair_estimate(
    IN p_repair_request_id uuid, IN p_technician_id uuid, IN p_labour_amount numeric, IN p_currency char(3), IN p_items jsonb,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_product_id uuid; v_purchase date; v_duration integer; v_estimate_id uuid := gen_random_uuid(); v_status varchar(40);
BEGIN
    SELECT rr.status,rr.registered_product_id,rp.purchase_date,wp.duration_in_months
      INTO v_status,v_product_id,v_purchase,v_duration
      FROM repair_requests rr JOIN registered_products rp ON rp.id=rr.registered_product_id
      JOIN warranty_policies wp ON wp.id=rp.warranty_policy_id
      WHERE rr.id=p_repair_request_id AND rr.assigned_technician_id=p_technician_id;
    IF v_status IS NULL OR v_status <> 'DIAGNOSED' THEN
        OPEN p_Data FOR SELECT id,repair_request_id,labour_amount,currency,decision,submitted_at FROM repair_estimates WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_submit_repair_estimate__a_diagnosed_repair_assigned_to_this_technician_is_required'; RETURN;
    END IF;
    IF CURRENT_DATE <= (v_purchase + make_interval(months => v_duration))::date THEN
        OPEN p_Data FOR SELECT id,repair_request_id,labour_amount,currency,decision,submitted_at FROM repair_estimates WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_submit_repair_estimate__an_estimate_is_only_required_for_out_of_warranty_repairs'; RETURN;
    END IF;
    INSERT INTO repair_estimates(id,repair_request_id,labour_amount,currency,submitted_by)
    VALUES(v_estimate_id,p_repair_request_id,p_labour_amount,p_currency,p_technician_id);
    INSERT INTO repair_estimate_items(estimate_id,description,quantity,unit_price)
    SELECT v_estimate_id,value->>'description',(value->>'quantity')::numeric,(value->>'unitPrice')::numeric
    FROM jsonb_array_elements(coalesce(p_items,'[]'::jsonb)) AS items(value);
    UPDATE repair_requests SET status='AWAITING_CUSTOMER_APPROVAL',updated_at=now() WHERE id=p_repair_request_id;
    INSERT INTO repair_status_history(repair_request_id,previous_status,next_status,changed_by,note)
    VALUES(p_repair_request_id,'DIAGNOSED','AWAITING_CUSTOMER_APPROVAL',p_technician_id,'Estimate submitted.');
    OPEN p_Data FOR SELECT id,repair_request_id,labour_amount,currency,decision,submitted_at FROM repair_estimates WHERE id=v_estimate_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_submit_repair_estimate__estimate_submitted_for_customer_approval';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_respond_to_repair_estimate(
    IN p_repair_request_id uuid, IN p_customer_id uuid, IN p_accept boolean,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_estimate_id uuid; v_old varchar(40); v_next varchar(40);
BEGIN
    SELECT re.id,rr.status INTO v_estimate_id,v_old FROM repair_estimates re JOIN repair_requests rr ON rr.id=re.repair_request_id
        WHERE rr.id=p_repair_request_id AND rr.customer_id=p_customer_id AND re.decision='PENDING';
    IF v_estimate_id IS NULL OR v_old <> 'AWAITING_CUSTOMER_APPROVAL' THEN
        OPEN p_Data FOR SELECT id,repair_request_id,labour_amount,currency,decision,submitted_at,responded_at FROM repair_estimates WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_respond_to_repair_estimate__pending_estimate_was_not_found_for_this_customer'; RETURN;
    END IF;
    v_next := CASE WHEN p_accept THEN 'IN_REPAIR' ELSE 'DECLINED' END;
    UPDATE repair_estimates SET decision=CASE WHEN p_accept THEN 'ACCEPTED' ELSE 'DECLINED' END,responded_at=now() WHERE id=v_estimate_id;
    UPDATE repair_requests SET status=v_next,updated_at=now() WHERE id=p_repair_request_id;
    INSERT INTO repair_status_history(repair_request_id,previous_status,next_status,changed_by,note)
    VALUES(p_repair_request_id,v_old,v_next,p_customer_id,CASE WHEN p_accept THEN 'Estimate accepted.' ELSE 'Estimate declined.' END);
    OPEN p_Data FOR SELECT id,repair_request_id,labour_amount,currency,decision,submitted_at,responded_at FROM repair_estimates WHERE id=v_estimate_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_respond_to_repair_estimate__estimate_decision_saved';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_start_in_warranty_repair(
    IN p_repair_request_id uuid, IN p_technician_id uuid, INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_status varchar(40); v_purchase date; v_duration integer;
BEGIN
    SELECT rr.status,rp.purchase_date,wp.duration_in_months INTO v_status,v_purchase,v_duration
      FROM repair_requests rr JOIN registered_products rp ON rp.id=rr.registered_product_id
      JOIN warranty_policies wp ON wp.id=rp.warranty_policy_id
      WHERE rr.id=p_repair_request_id AND rr.assigned_technician_id=p_technician_id;
    IF v_status IS NULL OR v_status <> 'DIAGNOSED' OR CURRENT_DATE > (v_purchase + make_interval(months => v_duration))::date THEN
        OPEN p_Data FOR SELECT id,status,updated_at FROM repair_requests WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_start_in_warranty_repair__only_diagnosed_in_warranty_repairs_can_start_without_an_accepted_estimate'; RETURN;
    END IF;
    UPDATE repair_requests SET status='IN_REPAIR',updated_at=now() WHERE id=p_repair_request_id;
    INSERT INTO repair_status_history(repair_request_id,previous_status,next_status,changed_by,note)
    VALUES(p_repair_request_id,'DIAGNOSED','IN_REPAIR',p_technician_id,'In-warranty repair started.');
    OPEN p_Data FOR SELECT id,status,updated_at FROM repair_requests WHERE id=p_repair_request_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_start_in_warranty_repair__repair_started';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_complete_repair(
    IN p_repair_request_id uuid, IN p_technician_id uuid, IN p_summary text,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_old varchar(40); v_report uuid := gen_random_uuid();
BEGIN
    SELECT status INTO v_old FROM repair_requests WHERE id=p_repair_request_id AND assigned_technician_id=p_technician_id;
    IF v_old IS NULL OR v_old <> 'IN_REPAIR' OR btrim(p_summary) = '' THEN
        OPEN p_Data FOR SELECT id,repair_request_id,summary,completed_by,completed_at FROM service_reports WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_complete_repair__repair_must_be_in_progress_and_include_a_completion_summary'; RETURN;
    END IF;
    INSERT INTO service_reports(id,repair_request_id,summary,completed_by) VALUES(v_report,p_repair_request_id,btrim(p_summary),p_technician_id);
    UPDATE repair_requests SET status='COMPLETED',updated_at=now() WHERE id=p_repair_request_id;
    INSERT INTO repair_status_history(repair_request_id,previous_status,next_status,changed_by,note)
    VALUES(p_repair_request_id,v_old,'COMPLETED',p_technician_id,btrim(p_summary));
    OPEN p_Data FOR SELECT id,repair_request_id,summary,completed_by,completed_at FROM service_reports WHERE id=v_report;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_complete_repair__repair_completed';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_record_repair_part(
    IN p_repair_request_id uuid, IN p_technician_id uuid, IN p_part_name varchar, IN p_quantity numeric, IN p_unit_cost numeric,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_id uuid := gen_random_uuid(); v_status varchar(40);
BEGIN
    SELECT status INTO v_status FROM repair_requests WHERE id=p_repair_request_id AND assigned_technician_id=p_technician_id;
    IF v_status IS NULL OR v_status <> 'IN_REPAIR' THEN
        OPEN p_Data FOR SELECT id,repair_request_id,part_name,quantity,unit_cost,recorded_at FROM repair_parts_used WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_record_repair_part__parts_can_only_be_recorded_for_an_assigned_repair_in_progress'; RETURN;
    END IF;
    INSERT INTO repair_parts_used(id,repair_request_id,part_name,quantity,unit_cost,recorded_by)
    VALUES(v_id,p_repair_request_id,btrim(p_part_name),p_quantity,p_unit_cost,p_technician_id);
    OPEN p_Data FOR SELECT id,repair_request_id,part_name,quantity,unit_cost,recorded_at FROM repair_parts_used WHERE id=v_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_record_repair_part__part_use_recorded';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_repair_history(
    IN p_repair_request_id uuid, IN p_requesting_user_id uuid, IN p_requesting_role varchar,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM repair_requests rr WHERE rr.id=p_repair_request_id AND
       (rr.customer_id=p_requesting_user_id OR rr.assigned_technician_id=p_requesting_user_id OR p_requesting_role='MANUFACTURER_ADMIN')) THEN
        OPEN p_Data FOR SELECT id,previous_status,next_status,changed_by,note,changed_at FROM repair_status_history WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_repair_history__repair_request_was_not_found_for_this_user'; RETURN;
    END IF;
    OPEN p_Data FOR SELECT id,previous_status,next_status,changed_by,note,changed_at FROM repair_status_history
       WHERE repair_request_id=p_repair_request_id ORDER BY changed_at;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_repair_history__repair_history_loaded';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_bootstrap_admin(
    IN p_email varchar, IN p_display_name varchar, IN p_password_hash text,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_id uuid := gen_random_uuid();
BEGIN
    PERFORM pg_advisory_xact_lock(hashtext('warrantycare-bootstrap-admin'));
    IF EXISTS(SELECT 1 FROM users WHERE role='MANUFACTURER_ADMIN') THEN
        OPEN p_Data FOR SELECT id,email,display_name,password_hash,role,is_active FROM users WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_bootstrap_admin__an_admin_account_has_already_been_created'; RETURN;
    END IF;
    INSERT INTO users(id,email,display_name,password_hash,role) VALUES(v_id,lower(btrim(p_email)),btrim(p_display_name),p_password_hash,'MANUFACTURER_ADMIN');
    OPEN p_Data FOR SELECT id,email,display_name,password_hash,role,is_active FROM users WHERE id=v_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_bootstrap_admin__initial_admin_account_created';
EXCEPTION WHEN unique_violation THEN
    OPEN p_Data FOR SELECT id,email,display_name,password_hash,role,is_active FROM users WHERE false;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_bootstrap_admin__that_email_is_already_registered';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_register_technician(
    IN p_admin_id uuid, IN p_service_centre_id uuid, IN p_email varchar, IN p_display_name varchar, IN p_password_hash text,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_id uuid := gen_random_uuid();
BEGIN
    IF NOT EXISTS(SELECT 1 FROM users WHERE id=p_admin_id AND role='MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_Data FOR SELECT id,email,display_name,role,service_centre_id FROM users WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_technician__manufacturer_admin_role_is_required'; RETURN;
    END IF;
    IF NOT EXISTS(SELECT 1 FROM service_centres WHERE id=p_service_centre_id AND is_active) THEN
        OPEN p_Data FOR SELECT id,email,display_name,role,service_centre_id FROM users WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_technician__active_service_centre_was_not_found'; RETURN;
    END IF;
    INSERT INTO users(id,email,display_name,password_hash,role,service_centre_id)
    VALUES(v_id,lower(btrim(p_email)),btrim(p_display_name),p_password_hash,'TECHNICIAN',p_service_centre_id);
    OPEN p_Data FOR SELECT id,email,display_name,role,service_centre_id FROM users WHERE id=v_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_technician__technician_account_created';
EXCEPTION WHEN unique_violation THEN
    OPEN p_Data FOR SELECT id,email,display_name,role,service_centre_id FROM users WHERE false;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_register_technician__that_email_is_already_registered';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_active_technicians(
    IN p_admin_id uuid, INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM users WHERE id=p_admin_id AND role='MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_Data FOR SELECT id,display_name,email,service_centre_id FROM users WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_active_technicians__manufacturer_admin_role_is_required'; RETURN;
    END IF;
    OPEN p_Data FOR SELECT id,display_name,email,service_centre_id FROM users WHERE role='TECHNICIAN' AND is_active ORDER BY display_name;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_active_technicians__technicians_loaded';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_admin_dashboard(INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    OPEN p_Data FOR
        SELECT (SELECT count(*)::integer FROM repair_requests WHERE status IN ('SUBMITTED','UNDER_REVIEW')) AS open_requests,
               (SELECT count(*)::integer FROM repair_requests WHERE status IN ('ASSIGNED','DIAGNOSED','IN_REPAIR','AWAITING_CUSTOMER_APPROVAL')) AS assigned_jobs,
               (SELECT count(*)::integer FROM repair_requests WHERE status NOT IN ('COMPLETED','DECLINED') AND created_at < now() - interval '7 days') AS overdue_jobs,
               (SELECT count(*)::integer FROM repair_requests WHERE status='COMPLETED') AS completed_jobs,
               (SELECT coalesce(avg(EXTRACT(EPOCH FROM (sr.completed_at - rr.created_at)) / 86400),0)::numeric(10,1)
                    FROM repair_requests rr JOIN service_reports sr ON sr.repair_request_id=rr.id) AS average_repair_days,
               coalesce((SELECT jsonb_agg(jsonb_build_object('name',issue_category,'count',issue_count) ORDER BY issue_count DESC)
                    FROM (SELECT issue_category,count(*)::integer AS issue_count FROM repair_requests GROUP BY issue_category ORDER BY count(*) DESC LIMIT 5) issues),'[]'::jsonb)::text AS common_issues,
               coalesce((SELECT jsonb_agg(jsonb_build_object('name',product_name,'count',issue_count) ORDER BY issue_count DESC)
                    FROM (SELECT pm.name AS product_name,count(*)::integer AS issue_count FROM repair_requests rr
                        JOIN registered_products rp ON rp.id=rr.registered_product_id JOIN product_models pm ON pm.id=rp.product_model_id
                        GROUP BY pm.name ORDER BY count(*) DESC LIMIT 5) models),'[]'::jsonb)::text AS most_repaired_models,
               coalesce((SELECT jsonb_agg(jsonb_build_object(
                    'id',recent.id,'registered_product_id',recent.registered_product_id,'product_name',recent.product_name,
                    'issue_description',recent.issue_description,'issue_category',recent.issue_category,'status',recent.status,
                    'created_at',recent.created_at,'updated_at',recent.updated_at,'assigned_technician_id',recent.assigned_technician_id))
                FROM (SELECT rr.id,rr.registered_product_id,pm.name AS product_name,rr.issue_description,rr.issue_category,
                    rr.status,rr.created_at,rr.updated_at,rr.assigned_technician_id FROM repair_requests rr
                    JOIN registered_products rp ON rp.id=rr.registered_product_id JOIN product_models pm ON pm.id=rp.product_model_id
                    ORDER BY rr.created_at DESC LIMIT 10) recent),'[]'::jsonb)::text AS recent_requests;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_admin_dashboard__dashboard_loaded';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_create_product_model(
    IN p_admin_id uuid, IN p_name varchar, IN p_manufacturer varchar, IN p_model_number varchar,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_id uuid := gen_random_uuid();
BEGIN
    IF NOT EXISTS(SELECT 1 FROM users WHERE id=p_admin_id AND role='MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_Data FOR SELECT id,name,manufacturer,model_number,is_active FROM product_models WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_product_model__manufacturer_admin_role_is_required'; RETURN;
    END IF;
    INSERT INTO product_models(id,name,manufacturer,model_number) VALUES(v_id,btrim(p_name),btrim(p_manufacturer),btrim(p_model_number));
    OPEN p_Data FOR SELECT id,name,manufacturer,model_number,is_active FROM product_models WHERE id=v_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_product_model__product_model_created';
EXCEPTION WHEN unique_violation THEN
    OPEN p_Data FOR SELECT id,name,manufacturer,model_number,is_active FROM product_models WHERE false;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_product_model__that_model_number_is_already_registered';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_create_warranty_policy(
    IN p_admin_id uuid, IN p_product_model_id uuid, IN p_name varchar, IN p_duration_in_months integer,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_id uuid := gen_random_uuid();
BEGIN
    IF NOT EXISTS(SELECT 1 FROM users WHERE id=p_admin_id AND role='MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_Data FOR SELECT id,product_model_id,name,duration_in_months,is_active FROM warranty_policies WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_warranty_policy__manufacturer_admin_role_is_required'; RETURN;
    END IF;
    IF NOT EXISTS(SELECT 1 FROM product_models WHERE id=p_product_model_id AND is_active) THEN
        OPEN p_Data FOR SELECT id,product_model_id,name,duration_in_months,is_active FROM warranty_policies WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_warranty_policy__active_product_model_was_not_found'; RETURN;
    END IF;
    INSERT INTO warranty_policies(id,product_model_id,name,duration_in_months)
    VALUES(v_id,p_product_model_id,btrim(p_name),p_duration_in_months);
    OPEN p_Data FOR SELECT id,product_model_id,name,duration_in_months,is_active FROM warranty_policies WHERE id=v_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_warranty_policy__warranty_policy_created';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_service_centres(
    IN p_admin_id uuid, INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM users WHERE id=p_admin_id AND role='MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_Data FOR SELECT id,name,address,is_active FROM service_centres WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_service_centres__manufacturer_admin_role_is_required'; RETURN;
    END IF;
    OPEN p_Data FOR SELECT id,name,address,is_active FROM service_centres WHERE is_active ORDER BY name;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_get_service_centres__service_centres_loaded';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_create_service_centre(
    IN p_admin_id uuid, IN p_name varchar, IN p_address text,
    INOUT p_Data refcursor, INOUT p_Status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_id uuid := gen_random_uuid();
BEGIN
    IF NOT EXISTS(SELECT 1 FROM users WHERE id=p_admin_id AND role='MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_Data FOR SELECT id,name,address,is_active FROM service_centres WHERE false;
        OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_service_centre__manufacturer_admin_role_is_required'; RETURN;
    END IF;
    INSERT INTO service_centres(id,name,address) VALUES(v_id,btrim(p_name),btrim(p_address));
    OPEN p_Data FOR SELECT id,name,address,is_active FROM service_centres WHERE id=v_id;
    OPEN p_Status FOR SELECT status_code, msg AS message FROM status_mst WHERE status_key = 'sp_create_service_centre__service_centre_created';
END;
$$;
COMMIT;
