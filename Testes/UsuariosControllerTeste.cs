using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using CadastroUsuarios.Controllers;
using CadastroUsuarios.Properties.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;


namespace CadastroUsuarios.Testes
{
    public class UsuariosControllerTeste
    {

    [Fact]
        public void Get_DeveRetornarUsuarios()
        {
            var controller = new UsuariosController();

            var result = controller.Get() as OkObjectResult;

            Assert.NotNull(result);
        }

        [Fact]
        public void GetSingle_DeveRetornarUsuarioPorId()
        {
            var controller = new UsuariosController();

            var result = controller.GetSingle(1) as OkObjectResult;

            Assert.NotNull(result);
            var usuario = result.Value as Usuario;
            Assert.Equal(1, usuario.Id);
        }

        [Fact]
        public void AddUsuario_DeveRetornarErroSeEmailInvalido()
        {
            var controller = new UsuariosController();
            var novoUsuario = new Usuario
            {
                Nome = "Teste",
                Email = "email-invalido",
                DataCriacao = DateTime.Now
            };

            var result = controller.AddUsuario(novoUsuario) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal("Email inválido!", result.Value);
        }
    }
}