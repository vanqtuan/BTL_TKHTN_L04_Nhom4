#ifndef __DHT22_H
#define __DHT22_H

#include "stm32f1xx_hal.h"

#define DHT22_PORT GPIOA       
#define DHT22_PIN  GPIO_PIN_1  

extern TIM_HandleTypeDef htim3; 


void DHT22_Send_Request(void);
uint8_t DHT22_Rec_Response(void);
uint8_t DHT22_Read_byte(void);
void DHT22_GetValue(float *temp, float *hum);

#endif /* __DHT22_H */
