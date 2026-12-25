using MySqlConnector;

namespace Salon_Lepote_MBelma;

public sealed class MysqlPodešavanja
{
    public static string ConnectionString { get; set; } =
        "Server=127.0.0.1;Port=3306;Database=salon_lepote_mbelma;Uid=root;Pwd=;CharSet=utf8mb4;ConnectionTimeout=5;";

    public static MySqlConnection CreateConnection() => new(ConnectionString);

    public string Server { get; set; } = "127.0.0.1";
    public uint Port { get; set; } = 3306;
    public string Database { get; set; } = "salon_lepote_mbelma";
    public string User { get; set; } = "root";
    public string Password { get; set; } = "";

    public string BuildConnectionString() =>
        $"Server={Server};Port={Port};Database={Database};Uid={User};Pwd={Password};CharSet=utf8mb4;ConnectionTimeout=5;";

    public MySqlConnection CreateInstanceConnection() => new(BuildConnectionString());
}