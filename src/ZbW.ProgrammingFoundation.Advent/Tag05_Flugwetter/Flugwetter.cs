namespace ZbW.ProgrammingFoundation.Advent.Tag05_Flugwetter;

// ============================================================
// TAG 5 – Rentier-Flugwetter (🧩 Coden | ⭐ Einfach | ~15 Min.)
//
// Liefert die Flugfreigabe für den Schlitten je nach Wetter.
//
// Anforderungen:
//   - enum Weather { Clear, Snow, Storm, Fog }
//   - GetClearance mit switch expression
//   - GetFlightInfo hängt bei Nebel mit ?: " – Rudolph vorne!" an
//   - Start gibt alle vier Wetterlagen aus
// ============================================================

/// <summary>
///   Mögliche Wetterlagen am Nordpol.
/// </summary>
public enum Weather
{
  Clear,
  Snow,
  Storm,
  Fog
}

public static class Flugwetter
{
  /// <summary>
  ///   Liefert die Flugfreigabe für eine Wetterlage.
  /// </summary>
  /// <param name="weather">Aktuelle Wetterlage.</param>
  /// <returns>Freigabetext.</returns>
  public static string GetClearance(Weather weather)
  {
    // TODO 1: switch expression
    //         return weather switch
    //         {
    //           Weather.Clear => "Start frei",
    //           ...
    //           _ => "Unbekannt"
    //         };
    return weather switch {
      Weather.Clear => "Start frei",
      Weather.Snow => "Start frei, langsam fliegen",
      Weather.Storm => "Kein Start",
      Weather.Fog => "Start frei",
      _ => "Unbekannt"
    };
  }

  /// <summary>
  ///   Liefert die Freigabe plus Zusatzinfo bei Nebel.
  /// </summary>
  /// <param name="weather">Aktuelle Wetterlage.</param>
  /// <returns>Freigabe, bei Nebel mit " – Rudolph vorne!".</returns>
  public static string GetFlightInfo(Weather weather)
  {
    string appendString = weather == Weather.Fog ? " – Rudolph vorne!" : "";
    return GetClearance(weather) + appendString;
  }

  /// <summary>
  ///   Gibt die Freigabe für alle vier Wetterlagen aus.
  /// </summary>
  public static void Start()
  {
    // TODO 3: Für jede Wetterlage eine Zeile ausgeben, z. B.
    //         Console.WriteLine($"{Weather.Clear}: {GetFlightInfo(Weather.Clear)}");

    Console.WriteLine("Flight Conditions for each Weather.");

    Console.WriteLine($"{Weather.Clear}: {GetFlightInfo(Weather.Clear)}");
    Console.WriteLine($"{Weather.Snow}: {GetFlightInfo(Weather.Snow)}");
    Console.WriteLine($"{Weather.Storm}: {GetFlightInfo(Weather.Storm)}");
    Console.WriteLine($"{Weather.Fog}: {GetFlightInfo(Weather.Fog)}");
  }
}
