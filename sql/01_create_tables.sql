-- 01_create_tables.sql (PostgreSQL eski sürümler için uyumlu)

-- logs table
DROP TABLE IF EXISTS logs CASCADE;
CREATE TABLE logs (
  log_id serial PRIMARY KEY,
  table_name varchar(100),
  operation varchar(50),
  record_id integer,
  log_time timestamp DEFAULT now()
);

-- persons (supertype)
DROP TABLE IF EXISTS persons CASCADE;
CREATE TABLE persons (
  person_id serial PRIMARY KEY,
  full_name varchar(200) NOT NULL,
  birth_date date
);

-- actors
DROP TABLE IF EXISTS actors CASCADE;
CREATE TABLE actors (
  actor_id integer PRIMARY KEY REFERENCES persons(person_id) ON DELETE CASCADE,
  imdb_id varchar(50)
);

-- directors
DROP TABLE IF EXISTS directors CASCADE;
CREATE TABLE directors (
  director_id integer PRIMARY KEY REFERENCES persons(person_id) ON DELETE CASCADE,
  award_count integer DEFAULT 0
);

-- studios
DROP TABLE IF EXISTS studios CASCADE;
CREATE TABLE studios (
  studio_id serial PRIMARY KEY,
  studio_name varchar(200) NOT NULL
);

-- movies
DROP TABLE IF EXISTS movies CASCADE;
CREATE TABLE movies (
  movie_id serial PRIMARY KEY,
  title varchar(300) NOT NULL,
  release_year integer,
  duration integer,
  budget numeric(18,2)
);

-- ratings
DROP TABLE IF EXISTS ratings CASCADE;
CREATE TABLE ratings (
  rating_id serial PRIMARY KEY,
  movie_id integer NOT NULL REFERENCES movies(movie_id) ON DELETE CASCADE,
  user_id integer,
  score integer
);

-- UNIQUE constraint
ALTER TABLE ratings
  ADD CONSTRAINT uq_ratings_user_movie UNIQUE (movie_id, user_id);

-- movieactors
DROP TABLE IF EXISTS movieactors CASCADE;
CREATE TABLE movieactors (
  movie_id integer NOT NULL REFERENCES movies(movie_id) ON DELETE CASCADE,
  actor_id integer NOT NULL REFERENCES actors(actor_id) ON DELETE CASCADE,
  PRIMARY KEY (movie_id, actor_id)
);

-- moviedirectors
DROP TABLE IF EXISTS moviedirectors CASCADE;
CREATE TABLE moviedirectors (
  movie_id integer NOT NULL REFERENCES movies(movie_id) ON DELETE CASCADE,
  director_id integer NOT NULL REFERENCES directors(director_id) ON DELETE CASCADE,
  PRIMARY KEY (movie_id, director_id)
);

-- moviestudios
DROP TABLE IF EXISTS moviestudios CASCADE;
CREATE TABLE moviestudios (
  movie_id integer NOT NULL REFERENCES movies(movie_id) ON DELETE CASCADE,
  studio_id integer NOT NULL REFERENCES studios(studio_id) ON DELETE CASCADE,
  PRIMARY KEY (movie_id, studio_id)
);
