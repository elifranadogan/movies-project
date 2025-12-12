-- 03_procedures.sql
-- Saklı yordamlar (procedures)

-- sp_add_movie
CREATE OR REPLACE PROCEDURE sp_add_movie(
  p_title text,
  p_release_year integer,
  p_duration integer,
  p_studio_id integer,
  p_budget numeric
)
LANGUAGE plpgsql AS $$
DECLARE
  new_movie_id integer;
BEGIN
  INSERT INTO movies(title, release_year, duration, budget)
  VALUES (p_title, p_release_year, p_duration, p_budget)
  RETURNING movie_id INTO new_movie_id;

  IF p_studio_id IS NOT NULL THEN
    INSERT INTO moviestudios(movie_id, studio_id) VALUES (new_movie_id, p_studio_id);
  END IF;

  INSERT INTO logs(table_name, operation, record_id) VALUES ('movies', 'INSERT', new_movie_id);
END;
$$;

-- sp_add_actor (creates person then actor)
CREATE OR REPLACE PROCEDURE sp_add_actor(
  p_full_name text,
  p_birthdate date,
  p_imdb text
)
LANGUAGE plpgsql AS $$
DECLARE
  new_person_id integer;
BEGIN
  INSERT INTO persons(full_name, birth_date) VALUES (p_full_name, p_birthdate)
  RETURNING person_id INTO new_person_id;

  INSERT INTO actors(actor_id, imdb_id) VALUES (new_person_id, p_imdb);

  INSERT INTO logs(table_name, operation, record_id) VALUES ('actors', 'INSERT', new_person_id);
END;
$$;

-- sp_add_rating
CREATE OR REPLACE PROCEDURE sp_add_rating(
  p_movie_id integer,
  p_user_id integer,
  p_score integer
)
LANGUAGE plpgsql AS $$
DECLARE
  new_rating_id integer;
BEGIN
  IF p_score < 1 OR p_score > 10 THEN
    RAISE EXCEPTION 'Score must be between 1 and 10';
  END IF;

  INSERT INTO ratings(movie_id, user_id, score)
  VALUES (p_movie_id, p_user_id, p_score)
  RETURNING rating_id INTO new_rating_id;

  INSERT INTO logs(table_name, operation, record_id) VALUES ('ratings', 'INSERT', new_rating_id);
END;
$$;

-- sp_add_studio
CREATE OR REPLACE PROCEDURE sp_add_studio(p_name text)
LANGUAGE plpgsql AS $$
DECLARE
  new_id integer;
BEGIN
  INSERT INTO studios(studio_name) VALUES (p_name) RETURNING studio_id INTO new_id;
  INSERT INTO logs(table_name, operation, record_id) VALUES ('studios', 'INSERT', new_id);
END;
$$;
