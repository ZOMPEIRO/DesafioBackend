using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using CadastroUsuarios.Properties.Models;
using Microsoft.AspNetCore.Mvc;
using CadastroUsuarios.Data;

namespace CadastroUsuarios.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class UsuariosController : ControllerBase
    {
        private static List<Usuario> usuarios = new List<Usuario>()

        {
            new Usuario() { Id = 1, Nome = "Felipe", Email = "felipezompeiro@gmail.com", DataCriacao = DateTime.Today },
            new Usuario() { Id = 2, Nome = "Kaique", Email = "kaique@gmail.com", DataCriacao = DateTime.Today },
             new Usuario() { Id = 3, Nome = "Gustavo", Email = "gustavo@gmail.com", DataCriacao = DateTime.Today }
        };


        [HttpGet("Get")]
        public IActionResult Get()
        {
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public IActionResult GetSingle(int id)
        {
            return Ok(usuarios.FirstOrDefault(us => us.Id == id));
        }


        [HttpPost]
        public IActionResult AddUsuario(Usuario novoUsuario)
    {
        // Validação de email
            var emailAttribute = new EmailAddressAttribute();

            if (!emailAttribute.IsValid(novoUsuario.Email))
            {
                return BadRequest("Email inválido!");
            }

            // ID autoincremental
            int proximoId = 4;

            novoUsuario.Id = proximoId;
            proximoId++;

            // Salva na "lista"
            usuarios.Add(novoUsuario);

            return Ok(novoUsuario);
        }
       /* public IActionResult AddUsuario(Usuario novoUsuario)
          {
              var emailAttribute = new EmailAddressAttribute();

              if (!emailAttribute.IsValid(novoUsuario.Email))
                {
                  return BadRequest("Email inválido!");
                }

                // Se passou na validação, salva

              usuarios.Add(novoUsuario);
              return Ok(usuarios);*/
    }   
        

    }
