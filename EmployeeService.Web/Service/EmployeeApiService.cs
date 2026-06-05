using EmployeeService.Models.Dtos;
using Newtonsoft.Json;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Web.Service
{
    public class EmployeeApiService : IEmployeeApiService
    {
        private readonly HttpClient _httpClient;

        public EmployeeApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<EmployeeDto> AddEmployee(EmployeeDto employee)
        {
            var json = JsonConvert.SerializeObject(employee);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            //var response = _httpClient.PostAsync("", content).Result;
            var response = await _httpClient.PostAsync("", content);
            response.EnsureSuccessStatusCode();
            //var responseJson = response.Content.ReadAsStringAsync().Result;
            var responseJson=await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<EmployeeDto>(responseJson);
        }

        public async Task<EmployeeDto> DeleteEmployee(int id)
        {
            var response = await _httpClient.DeleteAsync($"{id}");
            response.EnsureSuccessStatusCode() ;
            var json=await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<EmployeeDto>(json);
        }

        public async Task<List<EmployeeDto>> GetAll()
        {
            var response =await  _httpClient.GetAsync("");
            response.EnsureSuccessStatusCode();
            var jsonResponse = await response.Content.ReadAsStringAsync();
            var employees = JsonConvert.DeserializeObject<List<EmployeeDto>>(jsonResponse);
            return employees;
        }

        public async Task<EmployeeDto> GetById(int id)
        {
            var response = await _httpClient.GetAsync($"{id}");
            response.EnsureSuccessStatusCode();
            var jsonResponse=await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<EmployeeDto>(jsonResponse);
        }

        public async Task<EmployeeDto> UpdateEmployee(int id, EmployeeDto employee)
        {
            
            var jsonData=JsonConvert.SerializeObject(employee);
            var content=new StringContent(jsonData, Encoding.UTF8,"application/json");
            var response = await _httpClient.PutAsync($"{id}", content);
            response.EnsureSuccessStatusCode();
            var jsonResponse= await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<EmployeeDto>(jsonResponse);

        }
    }
}