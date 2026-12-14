-- Read-only counts across the database.
SELECT
    (SELECT count(*) FROM public.category) AS categories,
    (SELECT count(*) FROM public.food) AS foods,
    (SELECT count(*) FROM public.tags) AS tags,
    (SELECT count(*) FROM public.diets) AS diets,
    (SELECT count(*) FROM public.allergens) AS allergens,
    (SELECT count(*) FROM public.food_to_diets) AS food_diet_links,
    (SELECT count(*) FROM public.food_to_allergens) AS food_allergen_links;

-- Aggregate each relationship separately to avoid counting ingredients twice.
SELECT r.owner_id, count(*) AS recipes,
       sum((SELECT count(*) FROM public.ingredients i WHERE i.recipe_id = r.id)) AS ingredients,
       sum((SELECT count(*) FROM public.recipes_to_tags rt WHERE rt.recipe_id = r.id)) AS tag_links
FROM public.recipes r
GROUP BY r.owner_id
ORDER BY r.owner_id;

-- User import counts, without displaying personal identifiers or nutrition values.
SELECT (SELECT count(*) FROM public.users) AS users,
       (SELECT count(*) FROM public.nutrition_profile) AS profiles,
       (SELECT count(*) FROM public.users_to_allergens) AS user_allergens,
       (SELECT count(*) FROM public.users_to_diets) AS user_diets,
       (SELECT count(*) FROM public.avoided_food) AS avoided_foods;
