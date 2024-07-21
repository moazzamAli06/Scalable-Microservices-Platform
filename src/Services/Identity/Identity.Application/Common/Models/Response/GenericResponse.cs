using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.Common.Models.Response
{
	public class GenericResponse<T> where T: class
	{
		public GenericResponse()
		{
		}
		public GenericResponse(T data, string message = null)
		{
			Succeeded = true;
			Message = message;
			Data = data;
		}
		public GenericResponse(T data, string message = null, bool isSucceeded = true, int statusCode = 0)
		{
			Succeeded = isSucceeded;
			Message = message;
			Data = data;
			StatusCode = statusCode;
		}
		public GenericResponse(string message)
		{
			Succeeded = true;
			Message = message;
		}
		public bool Succeeded { get; set; }
		public string Message { get; set; }
		public int StatusCode { get; set; }
		public List<String> Errors { get; set; }
		public T Data { get; set; }
	}
}
