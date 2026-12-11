BEGIN;

UPDATE product_troubleshooting_guides
SET issue = CASE issue
        WHEN 'Power or heating complaint (demo)' THEN 'Power or heating complaint'
        WHEN 'Cooling complaint (demo)' THEN 'Cooling complaint'
        ELSE issue
    END,
    troubleshooting_notes = trim(E'\r\n ' FROM replace(
        troubleshooting_notes,
        'DEMO STARTER NOTE: Manufacturer admin review is required before production use.',
        ''
    )),
    updated_at = now()
WHERE issue IN ('Power or heating complaint (demo)', 'Cooling complaint (demo)');

COMMIT;
