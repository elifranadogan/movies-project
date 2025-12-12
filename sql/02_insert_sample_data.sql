-- 02_insert_sample_data.sql
-- Örnek veriler

-- Persons
INSERT INTO persons(full_name, birth_date) VALUES
('Leonardo DiCaprio', '1974-11-11'),
('Christopher Nolan', '1970-07-30'),
('Hugh Jackman', '1968-10-12')
ON CONFLICT DO NOTHING;

-- Actors (use person_id created above)
INSERT INTO actors(actor_id, imdb_id) VALUES
(1, 'nm0000138'),
(3, 'nm0000168')
ON CONFLICT DO NOTHING;

-- Directors
INSERT INTO directors(director_id, award_count) VALUES
(2, 5)
ON CONFLICT DO NOTHING;

-- Studios
INSERT INTO studios(studio_name) VALUES
('Warner Bros'), ('Universal Pictures')
ON CONFLICT DO NOTHING;

-- Movies
INSERT INTO movies(title, release_year, duration, budget) VALUES
('Inception', 2010, 148, 160000000),
('The Dark Knight', 2008, 152, 185000000),
('The Prestige', 2006, 130, 40000000)
ON CONFLICT DO NOTHING;

-- Junctions
INSERT INTO movieactors(movie_id, actor_id) VALUES
(1,1),
(3,3)
ON CONFLICT DO NOTHING;

INSERT INTO moviedirectors(movie_id, director_id) VALUES
(1,2),
(2,2)
ON CONFLICT DO NOTHING;

INSERT INTO moviestudios(movie_id, studio_id) VALUES
(1,1),
(2,1),
(3,2)
ON CONFLICT DO NOTHING;

-- Ratings
INSERT INTO ratings(movie_id, user_id, score) VALUES
(1, 1, 9),
(2, 2, 8)
ON CONFLICT DO NOTHING;
