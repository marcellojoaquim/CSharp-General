using System;
using ByteBank_ADM.Funcionarios;
using ByteBank_ADM.Parceria;

namespace ByteBank_ADM.SistemasInterno;


public class SistemaInterno
{
  public bool Logar(IAutenticavel autenticavel, string senha)
  {
    bool usuarioAutenticado = autenticavel.Autenticar(senha);

    if(usuarioAutenticado)
    {
      Console.WriteLine($"Bem vindo ao Sistema!! {autenticavel.Nome}");
      return true;
    }
      Console.WriteLine("Login ou Senha inválida.");
    return false;
  }

}
