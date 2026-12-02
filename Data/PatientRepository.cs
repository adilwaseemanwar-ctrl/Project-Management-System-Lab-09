using Hospital_Management_System.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Hospital_Management_System.Data
{
    public class PatientRepository
    {
        private readonly string _connectionString;

        public PatientRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Database connection string is missing.");
        }

        public async Task<List<Patient>> GetAllAsync()
        {
            var records = new List<Patient>();
            const string sql = @"SELECT Id, PatientName, Age, Gender, DoctorName, VisitDate, Status
                                 FROM dbo.Patients ORDER BY VisitDate DESC, Id DESC;";
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync()) records.Add(MapPatient(reader));
            return records;
        }

        public async Task<Patient?> GetByIdAsync(int id)
        {
            const string sql = @"SELECT Id, PatientName, Age, Gender, DoctorName, VisitDate, Status
                                 FROM dbo.Patients WHERE Id = @Id;";
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapPatient(reader) : null;
        }

        public async Task CreateAsync(Patient item)
        {
            const string sql = @"INSERT INTO dbo.Patients
                (PatientName, Age, Gender, DoctorName, VisitDate, Status)
                VALUES (@PatientName, @Age, @Gender, @DoctorName, @VisitDate, @Status);";
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            AddParameters(command, item);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateAsync(Patient item)
        {
            const string sql = @"UPDATE dbo.Patients SET PatientName=@PatientName, Age=@Age,
                Gender=@Gender, DoctorName=@DoctorName, VisitDate=@VisitDate, Status=@Status
                WHERE Id=@Id;";
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            AddParameters(command, item);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = item.Id;
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id)
        {
            const string sql = "DELETE FROM dbo.Patients WHERE Id=@Id;";
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        private static void AddParameters(SqlCommand command, Patient item)
        {
            command.Parameters.Add("@PatientName", SqlDbType.NVarChar, 100).Value = item.PatientName;
            command.Parameters.Add("@Age", SqlDbType.Int).Value = item.Age;
            command.Parameters.Add("@Gender", SqlDbType.NVarChar, 20).Value = item.Gender;
            command.Parameters.Add("@DoctorName", SqlDbType.NVarChar, 100).Value = item.DoctorName;
            command.Parameters.Add("@VisitDate", SqlDbType.Date).Value = item.VisitDate.Date;
            command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = item.Status;
        }

        private static Patient MapPatient(SqlDataReader reader) => new Patient
        {
            Id = reader.GetInt32(0),
            PatientName = reader.GetString(1),
            Age = reader.GetInt32(2),
            Gender = reader.GetString(3),
            DoctorName = reader.GetString(4),
            VisitDate = reader.GetDateTime(5),
            Status = reader.GetString(6)
        };
    }
}