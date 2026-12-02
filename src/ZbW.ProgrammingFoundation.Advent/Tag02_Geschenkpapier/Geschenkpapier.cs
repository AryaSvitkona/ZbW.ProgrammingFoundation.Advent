namespace ZbW.ProgrammingFoundation.Advent.Tag02_Geschenkpapier;

// ============================================================
// TAG 2 – Geschenkpapier-Rechner (🧩 Coden | ⭐ Einfach | ~15 Min.)
//
// Berechnet den Papierbedarf und den Preis für ein flaches Geschenk.
//
// Anforderungen:
//   - Breite und Höhe in cm mit decimal.TryParse einlesen
//   - Fläche = 2 × Breite × Höhe, plus 20 % Zuschlag
//   - Umrechnen in m² (÷ 10 000)
//   - Preis 0.85 CHF pro m²
//   - Ausgabe mit :F2
// ============================================================

public static class Geschenkpapier
{
  public const decimal PricePerSquareMeter = 0.85m;
  public const decimal SurchargeFactor = 1.2m;
  public const decimal SquareCentimetersPerSquareMeter = 10000m;

  /// <summary>
  ///   Berechnet den Papierbedarf in m² inklusive 20 % Zuschlag.
  /// </summary>
  /// <param name="widthCm">Breite des Geschenks in cm.</param>
  /// <param name="heightCm">Höhe des Geschenks in cm.</param>
  /// <returns>Papierbedarf in m².</returns>
  public static decimal CalculatePaperArea(decimal widthCm, decimal heightCm)
  {
    decimal surface = widthCm * heightCm * 2;
    return surface * SurchargeFactor / SquareCentimetersPerSquareMeter;
  }

  /// <summary>
  ///   Berechnet den Preis für eine Papierfläche.
  /// </summary>
  /// <param name="areaSquareMeters">Fläche in m².</param>
  /// <returns>Preis in CHF.</returns>
  public static decimal CalculatePrice(decimal areaSquareMeters)
  {
    return areaSquareMeters * PricePerSquareMeter;
  }

  /// <summary>
  ///   Startet den Geschenkpapier-Rechner auf der Konsole.
  /// </summary>
  public static void Start()
  {
    // First input
    Console.WriteLine("Length in cm:");
    string widthRawInput = Console.ReadLine();
    if (!decimal.TryParse(widthRawInput, out decimal width)|| width <= 0){
      Console.WriteLine("Length must be greater than 0.");
    }

    // Second input
    Console.WriteLine("Height in cm:");
    string heightRawInput = Console.ReadLine();
    if (!decimal.TryParse(heightRawInput, out decimal height) || height <= 0) {
      Console.WriteLine("Height must be greater than 0.");
    }

    decimal area = CalculatePaperArea(width, height);
    decimal price = CalculatePrice(area);

    Console.WriteLine($"Paper: {area:F2} m², Price: {price:F2} CHF");
  }
}
