//======================================================================================================================================================================================================================

#include <Wire.h>
#include <WiFi.h>
#include <MPU6050.h>
#include <HTTPClient.h>
#include <WiFiClient.h>
#include <WiFiManager.h>
#include <ArduinoJson.h>
#include "time.h"

const int buttonPin = 15;
MPU6050 mpu;
bool sendingData = false;
bool previousButtonState = HIGH;
unsigned long lastButtonPress = 0;
const int debounceDelay = 200;

int jogador_id = 1;
String tipo_treino = "Corrida";
String intensidade = "Media";
double velocidade_media = 1.0;
double distancia_percorrida = 1.0;

//======================================================================================================================================================================================================================
//======================================================================================================================================================================================================================

void setManualTime() {
  struct tm tm;
  tm.tm_year = 2025 - 1900;
  tm.tm_mon  = 5 - 1;
  tm.tm_mday = 10;
  tm.tm_hour = 14;
  tm.tm_min  = 0;
  tm.tm_sec  = 0;
  time_t t = mktime(&tm);
  struct timeval now = { .tv_sec = t };
  settimeofday(&now, nullptr);
}

//======================================================================================================================================================================================================================
//======================================================================================================================================================================================================================

void setup() {
  Serial.begin(115200);
  Wire.begin(21, 22);
  pinMode(buttonPin, INPUT_PULLUP);
  mpu.initialize();

  if (!mpu.testConnection()) while (1);

  WiFi.mode(WIFI_STA);
  WiFi.begin("NovaRede", "12345678");
  while (WiFi.status() != WL_CONNECTED) delay(1000);
  WiFi.mode(WIFI_STA);  // já está certo
  WiFi.setTxPower(WIFI_POWER_19_5dBm); 

  setManualTime();
  delay(2000);
}

//======================================================================================================================================================================================================================
//======================================================================================================================================================================================================================

void loop() {
  unsigned long currentMillis = millis();
  int buttonState = digitalRead(buttonPin);

  if (buttonState == LOW && previousButtonState == HIGH && (currentMillis - lastButtonPress) > debounceDelay) {
    sendingData = !sendingData;
    if (sendingData) {
      Serial.println("Iniciando envio de dados...");
    } else {
      Serial.println("Parando envio de dados...");
    }
    lastButtonPress = currentMillis;
  }

  previousButtonState = buttonState;

  if (sendingData) {
    int16_t ax, ay, az;
    mpu.getAcceleration(&ax, &ay, &az);

    if (ax != 0 || ay != 0 || az != 0) {
      Serial.print("ax: "); Serial.print(ax);
      Serial.print(" | ay: "); Serial.print(ay);
      Serial.print(" | az: "); Serial.println(az);

      StaticJsonDocument<512> doc;

      struct tm timeinfo;
      getLocalTime(&timeinfo);
      char dateBuffer[11];
      strftime(dateBuffer, sizeof(dateBuffer), "%Y-%m-%d", &timeinfo);

      doc["diatreino"] = dateBuffer;
      doc["tipotreino"] = tipo_treino;
      doc["intensidade"] = intensidade;
      doc["velocidademed"] = velocidade_media;
      doc["distpercorrida"] = distancia_percorrida;
      doc["jogador_id"] = jogador_id;

      String jsonPayload;
      serializeJson(doc, jsonPayload);
      Serial.println("JSON Payload: " + jsonPayload);

      WiFiClient client; // HTTP client, não seguro
      HTTPClient http;
      String url = "https://api-1uad.onrender.com/treinos";
      http.begin(client, url);

      http.addHeader("Content-Type", "application/json");

      int httpResponseCode = http.POST(jsonPayload);

      if (httpResponseCode > 0) {
        Serial.printf("[HTTP] POST... code: %d\n", httpResponseCode);
        String response = http.getString();
        Serial.println(response);
      } else {
        Serial.printf("[HTTP] POST... failed, error: %s\n", http.errorToString(httpResponseCode).c_str());
      }

      http.end();
    } else {
      Serial.println("Valores zerados. Continuando envio de dados...");
    }

    delay(500);
  }
}

//======================================================================================================================================================================================================================
//======================================================================================================================================================================================================================
