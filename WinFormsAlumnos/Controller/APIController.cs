using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using WinFormsAlumnos.Models;

namespace WinFormsAlumnos.Controller
{
    internal class APIController
    {
        //private static readonly HttpClient httpClient = new HttpClient
        //{
        //    Timeout = TimeSpan.FromSeconds(30)

        //};

        //public async Task<List<AlumnoModels>> GetAlumnosAsync(string url = "https://localhost:7079/api/Alumno"/*, CancellationToken cancellationToken = default*/)
        //{
        //    using var response = await httpClient.GetAsync(url).ConfigureAwait(false);
        //    response.EnsureSuccessStatusCode();

        //    var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        //    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        //    var lista = await JsonSerializer.DeserializeAsync<List<AlumnoModels>>(stream, options).ConfigureAwait(false);
        //    return lista ?? new List<AlumnoModels>();
        //}

        private static readonly HttpClient client = new() { Timeout = TimeSpan.FromSeconds(30) };
        private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };

        /// <summary>
        /// Obtiene JSON desde la URL indicada y lo deserializa a una lista de AlumnoModels.
        /// Retorna una lista vacía en caso de error.
        /// </summary>
        public async Task<List<AlumnoModels>> GetAlumnosAsync(string url = "https://localhost:7079/api/Alumno", CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(url)) return new();

            try
            {
                using var resp = await client.GetAsync(url, cancellationToken).ConfigureAwait(false);
                resp.EnsureSuccessStatusCode();
                await using var stream = await resp.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                var lista = await JsonSerializer.DeserializeAsync<List<AlumnoModels>>(stream, jsonOptions, cancellationToken).ConfigureAwait(false);
                return lista ?? new();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch
            {
                return new();
            }
        }

        /// <summary>
        /// Deserializa un string JSON ya disponible a List{AlumnoModels}.
        /// </summary>
        public List<AlumnoModels> FromJsonString(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new();
            try
            {
                return JsonSerializer.Deserialize<List<AlumnoModels>>(json, jsonOptions) ?? new();
            }
            catch
            {
                return new();
            }
        }

        /// <summary>
        /// Agrega un alumno mediante POST. Retorna true si la operación fue exitosa.
        /// </summary>
        public async Task<bool> AddAlumnoAsync(AlumnoModels alumno, string url = "https://localhost:7079/api/Alumno", CancellationToken cancellationToken = default)
        {
            if (alumno == null) return false;
            try
            {
                var json = JsonSerializer.Serialize(alumno);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                using var resp = await client.PostAsync(url, content, cancellationToken).ConfigureAwait(false);
                return resp.IsSuccessStatusCode;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Actualiza un alumno mediante PUT a la ruta {url}/{matricula}. Retorna true si la operación fue exitosa.
        /// </summary>
        public async Task<bool> UpdateAlumnoAsync(AlumnoModels alumno, string url = "https://localhost:7079/api/Alumno", CancellationToken cancellationToken = default)
        {
            if (alumno == null) return false;
            try
            {
                var requestUrl = string.IsNullOrWhiteSpace(url) ? "" : $"{url.TrimEnd('/')}/{alumno.Matricula}";
                var json = JsonSerializer.Serialize(alumno);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                using var resp = await client.PutAsync(requestUrl, content, cancellationToken).ConfigureAwait(false);
                return resp.IsSuccessStatusCode;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Elimina un alumno mediante DELETE a la ruta {url}/{matricula}. Retorna true si la operación fue exitosa.
        /// </summary>
        public async Task<bool> DeleteAlumnoAsync(int matricula, string url = "https://localhost:7079/api/Alumno", CancellationToken cancellationToken = default)
        {
            if (matricula <= 0) return false;
            try
            {
                var requestUrl = string.IsNullOrWhiteSpace(url) ? "" : $"{url.TrimEnd('/')}/{matricula}";
                using var resp = await client.DeleteAsync(requestUrl, cancellationToken).ConfigureAwait(false);
                return resp.IsSuccessStatusCode;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch
            {
                return false;
            }
        }
    }
}

