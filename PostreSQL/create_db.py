import psycopg2

def create_db(conn):
    with conn.cursor() as cur:
        # Создаем таблицу clients
        cur.execute("""
            CREATE TABLE IF NOT EXISTS clients (
                client_id SERIAL PRIMARY KEY,
                first_name VARCHAR(50) NOT NULL,
                last_name VARCHAR(50) NOT NULL,
                email VARCHAR(100) UNIQUE NOT NULL
            );
        """)
        
        # Создаем таблицу phones
        cur.execute("""
            CREATE TABLE IF NOT EXISTS phones (
                phone_id SERIAL PRIMARY KEY,
                client_id INTEGER REFERENCES clients(client_id) ON DELETE CASCADE,
                phone VARCHAR(20)
            );
        """)
        
        # Сохраняем изменения в базе данных
        conn.commit()

if __name__ == "__main__":
    # Подключение к базе данных
    try:
        conn = psycopg2.connect(
            database="clients_db", 
            user="postgres", 
            password="3556Kate", 
            host="localhost", 
            port="5432"
        )
        print("Connected to the database successfully.")
        
        # Вызов функции для создания структуры БД
        create_db(conn)
        print("Database structure created successfully.")
        
    except Exception as e:
        print(f"An error occurred: {e}")
    
    finally:
        if conn:
            conn.close()
            print("Connection closed.")
