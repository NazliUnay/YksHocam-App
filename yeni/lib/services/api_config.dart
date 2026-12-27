class ApiConfig {
  // Android emülatörü, bilgisayarın localhost'una 10.0.2.2 adresinden ulaşır.
  // Gerçek telefonda buraya bilgisayarın yerel ağ adresi yazılır.
  static const String sunucuUrl = "http://10.0.2.2:5094";

  static const String baseUrl = "$sunucuUrl/api";

  static const Map<String, String> headers = {
    "Content-Type": "application/json",
    "Accept": "application/json", // Bazı API'ler bunu zorunlu tutar
  };
}
