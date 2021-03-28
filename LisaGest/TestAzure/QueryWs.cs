using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Repository.Anagrafiche;
namespace DrBeachAdmin.TestAzure
{
    public class QueryWs
    {
        public enum CrudOperations
        { 
            List,
            Get,
            Put,
            Post,
            Delete
        }

        private string baseAddress = "http://wslisagest.azurewebsites.net/";

        public async Task RegistraUtente(AccountRegistration newAccount)
        {
            string uriAccount = baseAddress + "api/Account/";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(uriAccount);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = new HttpResponseMessage();
                // HTTP POST
                response = await client.PostAsJsonAsync(uriAccount + "Register", newAccount);
                //if (response.IsSuccessStatusCode)
                //{
                //    var a = 0;
                //}
                //else
                //{
                //    var b = 1;
                //}
            }
        }

        public async Task<Token> GetToken(TokenRequest request)
        {
            string uriToken = baseAddress + "Token";

            using (var client = new HttpClient())
            {
                var values = new List<KeyValuePair<string, string>>();
                values.Add(new KeyValuePair<string, string>("grant_type", request.grant_type));
                values.Add(new KeyValuePair<string, string>("username", request.username));
                values.Add(new KeyValuePair<string, string>("password", request.password));

                var content = new FormUrlEncodedContent(values);

                var response = await client.PostAsync(uriToken, content);

                Token responseString = await response.Content.ReadAsAsync<Token>();
                
                return responseString;
            }
            
            
        }

        public async Task<object> Lista<T>(Token token)
        { 
            if (typeof(T).Equals(typeof(List<Convenzione>)))
            {
                return await ListaConvenzioni(token);
            }
            if (typeof(T).Equals(typeof(List<Operatore>)))
            {
                return await ListaOperatori(token);
            }

            return default(T);
        }
        public async Task<List<Operatore>> ListaOperatori(Token token)
        {
            string uriOperatore = baseAddress + "api/Operatore/";

            List<Operatore> operatoreList = new List<Operatore>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(uriOperatore);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(token.token_type, token.access_token);

                HttpResponseMessage response = new HttpResponseMessage();

                response = await client.GetAsync("Get");
                if (response.IsSuccessStatusCode)
                {
                    operatoreList = await response.Content.ReadAsAsync<List<Operatore>>();
                }
            }
            return operatoreList;
        }
        public async Task<List<Convenzione>> ListaConvenzioni(Token token)
        {
            string uriConvenzione = baseAddress + "api/Convenzione/";
            List<Convenzione> operatoreList = new List<Convenzione>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(uriConvenzione);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(token.token_type, token.access_token); 


                HttpResponseMessage response = new HttpResponseMessage();

                response = await client.GetAsync("Get");
                if (response.IsSuccessStatusCode)
                {
                    operatoreList = await response.Content.ReadAsAsync<List<Convenzione>>();
                }
            }
            return operatoreList;
        }
    }
}
