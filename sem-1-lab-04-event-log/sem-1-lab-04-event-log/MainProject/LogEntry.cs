using System;

// Одна запись журнала сервера.
// Это класс (ссылочный тип), поэтому при фильтрации в новые массивы
// попадают ссылки на уже существующие записи, а не их копии.
public class LogEntry
{
    public DateTime Timestamp;
    public string Level;
    public string Category;
    public string Message;
}
