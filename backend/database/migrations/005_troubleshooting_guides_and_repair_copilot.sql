BEGIN;

CREATE TABLE IF NOT EXISTS product_troubleshooting_guides (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    product_model_id uuid NOT NULL REFERENCES product_models(id),
    issue varchar(300) NOT NULL CHECK (btrim(issue) <> ''),
    troubleshooting_notes text NOT NULL CHECK (btrim(troubleshooting_notes) <> ''),
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS ix_product_troubleshooting_guides_active_model
    ON product_troubleshooting_guides(product_model_id, is_active);

INSERT INTO status_mst(status_key, status_code, msg) VALUES
    ('sp_get_troubleshooting_guides__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_get_troubleshooting_guides__troubleshooting_guides_loaded', 200, 'Troubleshooting guides loaded.'),
    ('sp_create_troubleshooting_guide__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_create_troubleshooting_guide__active_product_model_was_not_found', 404, 'Active product model was not found.'),
    ('sp_create_troubleshooting_guide__troubleshooting_guide_created', 201, 'Troubleshooting guide created.'),
    ('sp_update_troubleshooting_guide__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_update_troubleshooting_guide__active_product_model_was_not_found', 404, 'Active product model was not found.'),
    ('sp_update_troubleshooting_guide__troubleshooting_guide_was_not_found', 404, 'Troubleshooting guide was not found.'),
    ('sp_update_troubleshooting_guide__troubleshooting_guide_updated', 200, 'Troubleshooting guide updated.'),
    ('sp_deactivate_troubleshooting_guide__manufacturer_admin_role_is_required', 403, 'Manufacturer admin role is required.'),
    ('sp_deactivate_troubleshooting_guide__troubleshooting_guide_was_not_found', 404, 'Troubleshooting guide was not found.'),
    ('sp_deactivate_troubleshooting_guide__troubleshooting_guide_deactivated', 200, 'Troubleshooting guide deactivated.'),
    ('sp_get_repair_copilot_context__technician_role_is_required', 403, 'Active technician role is required.'),
    ('sp_get_repair_copilot_context__assigned_repair_was_not_found', 404, 'Assigned repair was not found for this technician.'),
    ('sp_get_repair_copilot_context__repair_context_loaded', 200, 'Repair context loaded.')
ON CONFLICT (status_key) DO UPDATE SET status_code = EXCLUDED.status_code, msg = EXCLUDED.msg;

CREATE OR REPLACE PROCEDURE sp_get_troubleshooting_guides(
    IN p_admin_id uuid, INOUT p_data refcursor, INOUT p_status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = p_admin_id AND role = 'MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
            g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
            FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_get_troubleshooting_guides__manufacturer_admin_role_is_required';
        RETURN;
    END IF;
    OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
        g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
        FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id
        ORDER BY pm.manufacturer, pm.name, g.is_active DESC, g.issue;
    OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
        WHERE status_key = 'sp_get_troubleshooting_guides__troubleshooting_guides_loaded';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_create_troubleshooting_guide(
    IN p_admin_id uuid, IN p_product_model_id uuid, IN p_issue varchar, IN p_troubleshooting_notes text,
    INOUT p_data refcursor, INOUT p_status refcursor)
LANGUAGE plpgsql AS $$
DECLARE v_id uuid := gen_random_uuid();
BEGIN
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = p_admin_id AND role = 'MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
            g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
            FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_create_troubleshooting_guide__manufacturer_admin_role_is_required';
        RETURN;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM product_models WHERE id = p_product_model_id AND is_active) THEN
        OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
            g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
            FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_create_troubleshooting_guide__active_product_model_was_not_found';
        RETURN;
    END IF;
    INSERT INTO product_troubleshooting_guides(id, product_model_id, issue, troubleshooting_notes)
    VALUES (v_id, p_product_model_id, btrim(p_issue), btrim(p_troubleshooting_notes));
    OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
        g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
        FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE g.id = v_id;
    OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
        WHERE status_key = 'sp_create_troubleshooting_guide__troubleshooting_guide_created';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_update_troubleshooting_guide(
    IN p_admin_id uuid, IN p_guide_id uuid, IN p_product_model_id uuid, IN p_issue varchar, IN p_troubleshooting_notes text,
    INOUT p_data refcursor, INOUT p_status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = p_admin_id AND role = 'MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
            g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
            FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_update_troubleshooting_guide__manufacturer_admin_role_is_required';
        RETURN;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM product_models WHERE id = p_product_model_id AND is_active) THEN
        OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
            g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
            FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_update_troubleshooting_guide__active_product_model_was_not_found';
        RETURN;
    END IF;
    UPDATE product_troubleshooting_guides
    SET product_model_id = p_product_model_id, issue = btrim(p_issue),
        troubleshooting_notes = btrim(p_troubleshooting_notes), updated_at = now()
    WHERE id = p_guide_id;
    IF NOT FOUND THEN
        OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
            g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
            FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_update_troubleshooting_guide__troubleshooting_guide_was_not_found';
        RETURN;
    END IF;
    OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
        g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
        FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE g.id = p_guide_id;
    OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
        WHERE status_key = 'sp_update_troubleshooting_guide__troubleshooting_guide_updated';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_deactivate_troubleshooting_guide(
    IN p_admin_id uuid, IN p_guide_id uuid, INOUT p_data refcursor, INOUT p_status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = p_admin_id AND role = 'MANUFACTURER_ADMIN' AND is_active) THEN
        OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
            g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
            FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_deactivate_troubleshooting_guide__manufacturer_admin_role_is_required';
        RETURN;
    END IF;
    UPDATE product_troubleshooting_guides SET is_active = false, updated_at = now() WHERE id = p_guide_id;
    IF NOT FOUND THEN
        OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
            g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
            FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_deactivate_troubleshooting_guide__troubleshooting_guide_was_not_found';
        RETURN;
    END IF;
    OPEN p_data FOR SELECT g.id, g.product_model_id, pm.name AS product_name, pm.manufacturer, pm.model_number,
        g.issue, g.troubleshooting_notes, g.is_active, g.created_at, g.updated_at
        FROM product_troubleshooting_guides g JOIN product_models pm ON pm.id = g.product_model_id WHERE g.id = p_guide_id;
    OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
        WHERE status_key = 'sp_deactivate_troubleshooting_guide__troubleshooting_guide_deactivated';
END;
$$;

CREATE OR REPLACE PROCEDURE sp_get_repair_copilot_context(
    IN p_repair_request_id uuid, IN p_technician_id uuid, INOUT p_data refcursor, INOUT p_status refcursor)
LANGUAGE plpgsql AS $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM users WHERE id = p_technician_id AND role = 'TECHNICIAN' AND is_active) THEN
        OPEN p_data FOR SELECT rr.id AS repair_request_id, pm.id AS product_model_id, pm.name AS product_name,
            pm.manufacturer, pm.model_number, rr.issue_category, rr.issue_description AS customer_complaint, '[]'::text AS guides_json
            FROM repair_requests rr JOIN registered_products rp ON rp.id = rr.registered_product_id
            JOIN product_models pm ON pm.id = rp.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_get_repair_copilot_context__technician_role_is_required';
        RETURN;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM repair_requests WHERE id = p_repair_request_id AND assigned_technician_id = p_technician_id) THEN
        OPEN p_data FOR SELECT rr.id AS repair_request_id, pm.id AS product_model_id, pm.name AS product_name,
            pm.manufacturer, pm.model_number, rr.issue_category, rr.issue_description AS customer_complaint, '[]'::text AS guides_json
            FROM repair_requests rr JOIN registered_products rp ON rp.id = rr.registered_product_id
            JOIN product_models pm ON pm.id = rp.product_model_id WHERE false;
        OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
            WHERE status_key = 'sp_get_repair_copilot_context__assigned_repair_was_not_found';
        RETURN;
    END IF;
    OPEN p_data FOR
        SELECT rr.id AS repair_request_id, pm.id AS product_model_id, pm.name AS product_name,
            pm.manufacturer, pm.model_number, rr.issue_category, rr.issue_description AS customer_complaint,
            COALESCE((
                SELECT jsonb_agg(jsonb_build_object(
                    'id', g.id, 'product_model_id', g.product_model_id, 'product_name', pm.name,
                    'manufacturer', pm.manufacturer, 'model_number', pm.model_number,
                    'issue', g.issue, 'troubleshooting_notes', g.troubleshooting_notes,
                    'is_active', g.is_active, 'created_at', g.created_at, 'updated_at', g.updated_at
                ) ORDER BY g.issue)
                FROM product_troubleshooting_guides g
                WHERE g.product_model_id = rp.product_model_id AND g.is_active
            ), '[]'::jsonb)::text AS guides_json
        FROM repair_requests rr
        JOIN registered_products rp ON rp.id = rr.registered_product_id
        JOIN product_models pm ON pm.id = rp.product_model_id
        WHERE rr.id = p_repair_request_id AND rr.assigned_technician_id = p_technician_id;
    OPEN p_status FOR SELECT status_code, msg AS message FROM status_mst
        WHERE status_key = 'sp_get_repair_copilot_context__repair_context_loaded';
END;
$$;

-- Conservative demo-only starter notes for the two catalog models in migration 001.
-- Manufacturer admins should review and replace these before using the project with real products.
INSERT INTO product_troubleshooting_guides(product_model_id, issue, troubleshooting_notes)
SELECT pm.id, 'Power or heating complaint (demo)',
       E'DEMO STARTER NOTE: Manufacturer admin review is required before production use.\nDiagnostic check: Confirm the customer-reported symptom and record any displayed error code.\nDiagnostic check: Perform external visual inspection only.\nSafety restriction: Do not open the appliance, bypass safety interlocks, or test live electrical components.\nEscalation condition: Stop and escalate if there is visible damage, smoke, sparks, a burning smell, or repeated breaker trips.'
FROM product_models pm
WHERE pm.model_number = 'WC-AF-500'
  AND NOT EXISTS (SELECT 1 FROM product_troubleshooting_guides g WHERE g.product_model_id = pm.id AND g.issue = 'Power or heating complaint (demo)');

INSERT INTO product_troubleshooting_guides(product_model_id, issue, troubleshooting_notes)
SELECT pm.id, 'Cooling complaint (demo)',
       E'DEMO STARTER NOTE: Manufacturer admin review is required before production use.\nDiagnostic check: Record the customer-reported temperature and any displayed error code.\nDiagnostic check: Visually check whether the doors close fully and whether visible air vents are blocked.\nSafety restriction: Do not remove panels or handle refrigerant or electrical components.\nEscalation condition: Stop and escalate if an electrical hazard, suspected refrigerant leak, or burning smell is reported.'
FROM product_models pm
WHERE pm.model_number = 'WC-RF-300'
  AND NOT EXISTS (SELECT 1 FROM product_troubleshooting_guides g WHERE g.product_model_id = pm.id AND g.issue = 'Cooling complaint (demo)');

COMMIT;
