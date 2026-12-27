using System;
using System.Text.Json;
using System.Xml.Serialization;

namespace SerializadorJsonEXml;

public static class Serializador
{

  public static void SerializaParaXML<T>(List<T> obj, string caminho)
  {
    ArgumentNullException.ThrowIfNull(obj);

    var xmlSerializador = new XmlSerializer(typeof(List<T>));

    try
    {
      using (var fs = new FileStream(caminho, FileMode.Create))
      using (StreamWriter streamWriter = new StreamWriter(fs))
      {
        xmlSerializador.Serialize(streamWriter, obj);
      }

    }
    catch (Exception e)
    {

      throw new Exception(e.Message);
    }
  }


  public static void SerializaParaJson<T>(List<T> obj, string caminho)
  {
    ArgumentNullException.ThrowIfNull(obj);

    try
    {

      using (var fs = new FileStream(caminho, FileMode.Create))
      {
        JsonSerializer.Serialize(fs, obj);
      }

    }
    catch (Exception e)
    {

      throw new Exception(e.Message);
    }
  }

}
