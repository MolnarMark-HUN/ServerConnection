using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServerConnection
{
    internal class ServerConnection
    {
        HttpClient client = new HttpClient();
        string token = string.Empty;
        public ServerConnection(string baseurl)
        {
            client.BaseAddress =new Uri(baseurl);

        }
        public async Task<bool> Register(string name, string password,string email,DateOnly birthDate)
        {
            try
            {
                var jsondata = new
                {
                    name = name,
                    password = password,
                    email = email,
                    birthDate=birthDate
                };
                string jsonString = JsonSerializer.Serialize(jsondata);
                var SendThis = new StringContent(jsonString, Encoding.UTF8);
                HttpResponseMessage response = await client.PostAsync("/register",SendThis);
                Message onemessage = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStreamAsync());
                response.EnsureSuccessStatusCode();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            return true;
        }
        public async Task<bool> Login(string name, string password, string email, DateOnly birthDate)
        {
            try
            {
                var jsondata = new
                {
                    username = name,
                    password = password,
                };
                string jsonString = JsonSerializer.Serialize(jsondata);
                var SendThis = new StringContent(jsonString, Encoding.UTF8);
                HttpResponseMessage response = await client.PostAsync("/login", SendThis);
                Message onemessage = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStreamAsync());
                response.EnsureSuccessStatusCode();
                token = onemessage.token;
                client.DefaultRequestHeaders.Add("authorization", "Bearer" + token);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            return true;
        }
        public async Task Deleteuser()
        {
            try
            {
                HttpResponseMessage response = await client.DeleteAsync("/profile");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public async Task<bool> ChangePassword( string newpassword)
        {
            try
            {
                var jsondata = new
                {
                    newpassword
                };
                string jsonString = JsonSerializer.Serialize(jsondata);
                var SendThis = new StringContent(jsonString, Encoding.UTF8);
                HttpResponseMessage response = await client.PatchAsync("/profile", SendThis);
                Message onemessage = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStreamAsync());
                response.EnsureSuccessStatusCode();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            return true;
        }
        public async Task<bool> ChangeUsername(string newusername)
        {
            try
            {
                var jsondata = new
                {
                    newusername
                };
                string jsonString = JsonSerializer.Serialize(jsondata);
                var SendThis = new StringContent(jsonString, Encoding.UTF8);
                HttpResponseMessage response = await client.PutAsync("/profile", SendThis);
                Message onemessage = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStreamAsync());
                response.EnsureSuccessStatusCode();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            return true;
        }
        public async Task<List<Profile>> GetProfile()
        {
            List<Profile> data = new();
            try
            {
                HttpResponseMessage response = await client.GetAsync("/profile");
                string responsestring = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();
                data = JsonSerializer.Deserialize<List<Profile>>(responsestring);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return data;
            }
            return data;
        }
        public async Task<List<Description>> GetDescription()
        {
            List<Profile> data = new();
            try
            {
                HttpResponseMessage response = await client.GetAsync("/description");
                string responsestring = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();
                data = JsonSerializer.Deserialize<List<Profile>>(responsestring);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return data;
            }
            return data;
        }
        public async Task<bool> PostDescription(string interestedIn, string gender, int height, int weight)
        {
            try
            {
                var jsondata = new
                {
                    interestedIn,
                    gender,
                    height,
                    weight
                };
                string jsonString = JsonSerializer.Serialize(jsondata);
                StringContent SendThis = new StringContent(jsonString, Encoding.UTF8);
                HttpResponseMessage response = await client.PostAsync("/description", SendThis);
                Message onemessage = JsonSerializer.Deserialize<Message>(await response.Content.ReadAsStreamAsync());
                response.EnsureSuccessStatusCode();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            return true;
        }
    }
}
