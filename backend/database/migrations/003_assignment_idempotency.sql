-- Prevent repeated assignment of the same technician from adding duplicate history.
-- Run this migration once in pgAdmin against the WarrantyCare database.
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
