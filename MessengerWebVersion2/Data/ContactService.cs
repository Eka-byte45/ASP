using Dapper;
using Microsoft.Data.SqlClient;
using MessengerWebVersion2.Components.Models;
namespace MessengerWebVersion2.Data;
using Microsoft.Extensions.Configuration;


public class ContactService
{
	private readonly string _connectionString;

	public ContactService(IConfiguration configuration)
	{
		_connectionString = configuration.GetConnectionString("MessengerWebVersion2Context");
	}
	
	public async Task<List<ContactItemDto>> GetContactListAsync(long currentUserId)
	{
		const string sql = @"
				SELECT
					c.contact_user_id,
					u.username AS display_name ,
					u.avatar_path AS avatar_url,
					c.[status]
				FROM Contacts c
				INNER JOIN Users u ON c.contact_user_id = u.[user_id]
				WHERE c.[user_id] = @Uid AND c.[status] = 'accepted'";
		await using var connection = new SqlConnection(_connectionString);
		return (await connection.QueryAsync<ContactItemDto>(sql, new {Uid = currentUserId})).AsList();
	}
}
