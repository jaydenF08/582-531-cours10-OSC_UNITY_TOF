#include <Arduino.h>
#include <M5_PbHub.h>   
#include <MicroOscSlip.h>    
#include <VL53L0X.h>
VL53L0X  myTOF; 
MicroOscSlip<128> monOsc(&Serial); 


#define KEY_CHANNEL_ANGLE 0
M5_PbHub myPbHub; 


void setup() {
  Wire.begin();
  myPbHub.begin();
  Serial.begin(115200);
  myTOF.init();
}

void loop() {


  int maLectureAnalogique = myPbHub.analogRead(KEY_CHANNEL_ANGLE);
  monOsc.sendInt("/angle", maLectureAnalogique);

  int mesure = myTOF.readRangeSingleMillimeters();
  monOsc.sendInt("/TOF", mesure);



  delay(20);
} 

