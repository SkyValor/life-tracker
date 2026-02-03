SELECT id
FROM Link AS link, json_each(link.tag_ids) 
WHERE json_each.value IN (@search_ids);
