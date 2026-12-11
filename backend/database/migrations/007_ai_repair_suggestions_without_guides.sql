BEGIN;

DROP PROCEDURE IF EXISTS sp_get_troubleshooting_guides(uuid, refcursor, refcursor);
DROP PROCEDURE IF EXISTS sp_create_troubleshooting_guide(uuid, uuid, character varying, text, refcursor, refcursor);
DROP PROCEDURE IF EXISTS sp_update_troubleshooting_guide(uuid, uuid, uuid, character varying, text, refcursor, refcursor);
DROP PROCEDURE IF EXISTS sp_deactivate_troubleshooting_guide(uuid, uuid, refcursor, refcursor);

DELETE FROM status_mst
WHERE status_key IN (
    'sp_get_troubleshooting_guides__manufacturer_admin_role_is_required',
    'sp_get_troubleshooting_guides__troubleshooting_guides_loaded',
    'sp_create_troubleshooting_guide__manufacturer_admin_role_is_required',
    'sp_create_troubleshooting_guide__active_product_model_was_not_found',
    'sp_create_troubleshooting_guide__troubleshooting_guide_created',
    'sp_update_troubleshooting_guide__manufacturer_admin_role_is_required',
    'sp_update_troubleshooting_guide__active_product_model_was_not_found',
    'sp_update_troubleshooting_guide__troubleshooting_guide_was_not_found',
    'sp_update_troubleshooting_guide__troubleshooting_guide_updated',
    'sp_deactivate_troubleshooting_guide__manufacturer_admin_role_is_required',
    'sp_deactivate_troubleshooting_guide__troubleshooting_guide_was_not_found',
    'sp_deactivate_troubleshooting_guide__troubleshooting_guide_deactivated'
);

CREATE OR REPLACE PROCEDURE sp_get_repair_copilot_context(
    IN p_repair_request_id uuid,
    IN p_technician_id uuid,
    INOUT p_data refcursor,
    INOUT p_status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM users
        WHERE id = p_technician_id AND role = 'TECHNICIAN' AND is_active
    ) THEN
        OPEN p_data FOR
            SELECT rr.id AS repair_request_id, pm.id AS product_model_id, pm.name AS product_name,
                pm.manufacturer, pm.model_number, rr.issue_category,
                rr.issue_description AS customer_complaint
            FROM repair_requests rr
            JOIN registered_products rp ON rp.id = rr.registered_product_id
            JOIN product_models pm ON pm.id = rp.product_model_id
            WHERE false;
        OPEN p_status FOR
            SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_get_repair_copilot_context__technician_role_is_required';
        RETURN;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM repair_requests
        WHERE id = p_repair_request_id AND assigned_technician_id = p_technician_id
    ) THEN
        OPEN p_data FOR
            SELECT rr.id AS repair_request_id, pm.id AS product_model_id, pm.name AS product_name,
                pm.manufacturer, pm.model_number, rr.issue_category,
                rr.issue_description AS customer_complaint
            FROM repair_requests rr
            JOIN registered_products rp ON rp.id = rr.registered_product_id
            JOIN product_models pm ON pm.id = rp.product_model_id
            WHERE false;
        OPEN p_status FOR
            SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_get_repair_copilot_context__assigned_repair_was_not_found';
        RETURN;
    END IF;

    OPEN p_data FOR
        SELECT rr.id AS repair_request_id, pm.id AS product_model_id, pm.name AS product_name,
            pm.manufacturer, pm.model_number, rr.issue_category,
            rr.issue_description AS customer_complaint
        FROM repair_requests rr
        JOIN registered_products rp ON rp.id = rr.registered_product_id
        JOIN product_models pm ON pm.id = rp.product_model_id
        WHERE rr.id = p_repair_request_id AND rr.assigned_technician_id = p_technician_id;

    OPEN p_status FOR
        SELECT status_code, msg AS message FROM status_mst
        WHERE status_key = 'sp_get_repair_copilot_context__repair_context_loaded';
END;
$$;

COMMIT;
