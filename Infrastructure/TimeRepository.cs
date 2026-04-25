using MySql.Data.MySqlClient;
using System.Data;
using TimeAssignmentAPI.Application;
using TimeAssignmentAPI.Domain;
using static System.Runtime.InteropServices.JavaScript.JSType;
using TimeAssignmentAPI.Services;

namespace TimeAssignmentAPI.Infrastructure
{
    public class TimeRepository : ITimeRepository
    {
        private readonly IConfiguration _config;
        private  readonly Dictionary<string, Dictionary<string, int>> _data;
        private readonly EncryptionService _encryptionService;

        public TimeRepository(IConfiguration config, EncryptionService encryptionService)
        {
            _config = config;
            _encryptionService = encryptionService;

              Dictionary<string, Dictionary<string, int>> data  = new()
             {
                 { "SetA", new() { { "One", 1 }, { "Two", 2 } } },
                 { "SetB", new() { { "Three", 3 }, { "Four", 4 } } },
                 { "SetC", new() { { "Five", 5 }, { "Six", 6 } } },
                 { "SetD", new() { { "Seven", 7 }, { "Eight", 8 } } },
                 { "SetE", new() { { "Nine", 9 }, { "Ten", 10 } } }
             };

            _data = data;
        }

        public async Task<List<string>> GetTimePlain(TimeRequest request)
        {
            var result = new List<string>();

            if (string.IsNullOrWhiteSpace(request.Input))
                return new List<string> { "EMPTY" };

            var parts = request.Input.Split('-');

            if (parts.Length != 2 || !_data.ContainsKey(parts[0]) || !_data[parts[0]].ContainsKey(parts[1]))
                return new List<string> { "EMPTY" };

            int count = _data[parts[0]][parts[1]];

            for (int i = 0; i < count; i++)
            {
                result.Add(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
                await Task.Delay(1000);
            }

            return result;
        }

        //Encrypted
        //public async Task<List<string>> GetTimeEncrypted(TimeRequest request)
        //{
        //    var result = new List<string>();

        //    if (string.IsNullOrWhiteSpace(request.Input))
        //        return new List<string> { "EMPTY" };

        //    //var decryptedInput = _encryptionService.Decrypt(request.Input);
        //    var decryptedInput = _encryptionService.Decrypt(request.Input);
        //    Console.WriteLine("Decrypted Input: " + decryptedInput);
        //    var parts = decryptedInput.Split('-');

        //    if (parts.Length != 2 || !_data.ContainsKey(parts[0]) || !_data[parts[0]].ContainsKey(parts[1]))
        //        return new List<string> { "EMPTY" };

        //    int count = _data[parts[0]][parts[1]];

        //    for (int i = 0; i < count; i++)
        //    {
        //        var time = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
        //        result.Add(_encryptionService.Encrypt(time));
        //        await Task.Delay(1000);
        //    }

        //    return result;
        //}


        public async Task<List<string>> GetTimeEncrypted(TimeRequest request)
        {
            var result = new List<string>();

            if (string.IsNullOrWhiteSpace(request.Input))
                return new List<string> { "EMPTY" };

            string decryptedInput;

            try
            {
                decryptedInput = _encryptionService.Decrypt(request.Input).Trim();
                Console.WriteLine("Decrypted Input: " + decryptedInput);
            }
            catch
            {
                return new List<string> { "INVALID ENCRYPTED INPUT" };
            }

            var parts = decryptedInput.Split('-');

            if (parts.Length != 2 ||
                !_data.ContainsKey(parts[0]) ||
                !_data[parts[0]].ContainsKey(parts[1]))
            {
                return new List<string> { "EMPTY" };
            }

            int count = _data[parts[0]][parts[1]];

            for (int i = 0; i < count; i++)
            {
                var time = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                result.Add(_encryptionService.Encrypt(time));
                await Task.Delay(1000);
            }

            return result;
        }


        //End............../////

        //public async Task<List<string>> GetTime(TimeRequest request)
        //{
        //    var result = new List<string>();

        //    if (string.IsNullOrWhiteSpace(request.Input))
        //        return new List<string> { "EMPTY" };

        // //   var parts = request.Input.Split('-');

        //    //if (parts.Length != 2)
        //    //    return new List<string> { "EMPTY" };

        //    //string setName = parts[0];
        //    //string keyName = parts[1];

        //   // int count = 0;

        //    if (string.IsNullOrEmpty(request.Input))
        //        return new List<string> { "Input required" };

        //    var decryptedInput = _encryptionService.Decrypt(request.Input); 
        //    var parts = request.Input.Split('-');

        //    if (parts.Length != 2 ||  !_data.ContainsKey(parts[0]) ||    !_data[parts[0]].ContainsKey(parts[1]))
        //    {
        //        return new List<string> { "EMPTY" };
        //    }

        //    int count = _data[parts[0]][parts[1]];

        //    for (int i = 0; i < count; i++)
        //    {
        //        //result.Add(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
        //        var time = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
        //        result.Add(_encryptionService.Encrypt(time));
        //        await Task.Delay(1000); // 1 sec delay
        //    }


        //    return result;
        //}

        //End////

        //public async Task<List<string>> GetTime(TimeRequest request)
        //{
        //    var result = new List<string>();

        //    if (string.IsNullOrWhiteSpace(request.Input))
        //        return new List<string> { "EMPTY" };

        //    var parts = request.Input.Split('-');

        //    if (parts.Length != 2)
        //        return new List<string> { "EMPTY" };

        //    string setName = parts[0];
        //    string keyName = parts[1];

        //    int count = 0;

        //    string connStr = _config.GetConnectionString("DefaultConnection");

        //    using (MySqlConnection con = new MySqlConnection(connStr))
        //    {
        //        await con.OpenAsync();

        //        string query = @"
        //            SELECT sd.Value
        //            FROM Sets s
        //            INNER JOIN SetDetails sd ON s.Id = sd.SetId
        //            WHERE s.SetName = @setName AND sd.KeyName = @keyName
        //        ";

        //        using (MySqlCommand cmd = new MySqlCommand(query, con))
        //        {
        //            cmd.Parameters.AddWithValue("@setName", setName);
        //            cmd.Parameters.AddWithValue("@keyName", keyName);

        //            var dbResult = await cmd.ExecuteScalarAsync();

        //            if (dbResult == null)
        //                return new List<string> { "EMPTY" };

        //            count = Convert.ToInt32(dbResult);
        //        }
        //    }

        //    // Generate timestamps
        //    for (int i = 0; i < count; i++)
        //    {
        //        result.Add(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));
        //        await Task.Delay(1000);
        //    }

        //    return result;
        //}
    }
}