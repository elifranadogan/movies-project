-- 04_triggers.sql
-- Log fonksiyonları ve tetikleyiciler + budget kontrol + rating uniqueness check function

-- movies log function + trigger
CREATE OR REPLACE FUNCTION fn_log_movies() RETURNS trigger AS $$
BEGIN
  IF TG_OP = 'INSERT' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('movies','INSERT', NEW.movie_id);
    RETURN NEW;
  ELSIF TG_OP = 'UPDATE' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('movies','UPDATE', NEW.movie_id);
    RETURN NEW;
  ELSIF TG_OP = 'DELETE' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('movies','DELETE', OLD.movie_id);
    RETURN OLD;
  END IF;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_movies_log
AFTER INSERT OR UPDATE OR DELETE ON movies
FOR EACH ROW EXECUTE FUNCTION fn_log_movies();

-- actors log function + trigger
CREATE OR REPLACE FUNCTION fn_log_actors() RETURNS trigger AS $$
BEGIN
  IF TG_OP = 'INSERT' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('actors','INSERT', NEW.actor_id);
    RETURN NEW;
  ELSIF TG_OP = 'UPDATE' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('actors','UPDATE', NEW.actor_id);
    RETURN NEW;
  ELSIF TG_OP = 'DELETE' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('actors','DELETE', OLD.actor_id);
    RETURN OLD;
  END IF;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_actors_log
AFTER INSERT OR UPDATE OR DELETE ON actors
FOR EACH ROW EXECUTE FUNCTION fn_log_actors();

-- ratings log
CREATE OR REPLACE FUNCTION fn_log_ratings() RETURNS trigger AS $$
BEGIN
  IF TG_OP = 'INSERT' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('ratings','INSERT', NEW.rating_id);
    RETURN NEW;
  ELSIF TG_OP = 'UPDATE' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('ratings','UPDATE', NEW.rating_id);
    RETURN NEW;
  ELSIF TG_OP = 'DELETE' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('ratings','DELETE', OLD.rating_id);
    RETURN OLD;
  END IF;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_ratings_log
AFTER INSERT OR UPDATE OR DELETE ON ratings
FOR EACH ROW EXECUTE FUNCTION fn_log_ratings();

-- studios log
CREATE OR REPLACE FUNCTION fn_log_studios() RETURNS trigger AS $$
BEGIN
  IF TG_OP = 'INSERT' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('studios','INSERT', NEW.studio_id);
    RETURN NEW;
  ELSIF TG_OP = 'UPDATE' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('studios','UPDATE', NEW.studio_id);
    RETURN NEW;
  ELSIF TG_OP = 'DELETE' THEN
    INSERT INTO logs(table_name, operation, record_id) VALUES ('studios','DELETE', OLD.studio_id);
    RETURN OLD;
  END IF;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_studios_log
AFTER INSERT OR UPDATE OR DELETE ON studios
FOR EACH ROW EXECUTE FUNCTION fn_log_studios();

-- budget check (prevent negative budgets)
CREATE OR REPLACE FUNCTION fn_chk_budget() RETURNS trigger AS $$
BEGIN
  IF NEW.budget < 0 THEN
    RAISE EXCEPTION 'Budget cannot be negative';
  END IF;
  RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_movies_budget
BEFORE INSERT OR UPDATE ON movies
FOR EACH ROW EXECUTE FUNCTION fn_chk_budget();

-- rating uniqueness optionally enforced by unique constraint already added in 01_create_tables.sql
-- but if you prefer an explicit check trigger (redundant if unique constraint exists):
CREATE OR REPLACE FUNCTION fn_chk_rating_unique() RETURNS trigger AS $$
BEGIN
  IF EXISTS (SELECT 1 FROM ratings r WHERE r.movie_id = NEW.movie_id AND r.user_id = NEW.user_id) THEN
    RAISE EXCEPTION 'User already rated this movie';
  END IF;
  RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- If you decide to use the trigger (not necessary if unique constraint present), uncomment:
-- CREATE TRIGGER trg_ratings_unique BEFORE INSERT ON ratings FOR EACH ROW EXECUTE FUNCTION fn_chk_rating_unique();
