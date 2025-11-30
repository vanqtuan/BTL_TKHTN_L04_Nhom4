#include "stm32f1xx_hal.h"
#include "stm32f1xx_hal_gpio.h"
#include "DHT22.h"

//Using Timer3, cau hinh 1 tick = 1us

#define DHT22_PORT GPIOA
#define DHT22_PIN GPIO_PIN_1

extern TIM_HandleTypeDef htim3;



static void delay (uint16_t time){
	__HAL_TIM_SetCounter(&htim3,0);
	while((__HAL_TIM_GetCounter(&htim3))<time);
}
static void Set_Pin_Output (GPIO_TypeDef *GPIOx, uint16_t GPIO_Pin){
	GPIO_InitTypeDef GPIO_InitStruct = {0};
	GPIO_InitStruct.Pin = GPIO_Pin;
	GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
	GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_LOW;
	HAL_GPIO_Init(GPIOx, &GPIO_InitStruct);
}
static void Set_Pin_Input (GPIO_TypeDef *GPIOx, uint16_t GPIO_Pin){
	GPIO_InitTypeDef GPIO_InitStruct = {0};
	GPIO_InitStruct.Pin = GPIO_Pin;
	GPIO_InitStruct.Mode = GPIO_MODE_INPUT;
	GPIO_InitStruct.Pull = GPIO_PULLUP;
	HAL_GPIO_Init(GPIOx, &GPIO_InitStruct);
}
//--------------DHT22 Function-------------------------
void DHT22_Send_Request(void){
	Set_Pin_Output(DHT22_PORT, DHT22_PIN); 
	HAL_GPIO_WritePin (DHT22_PORT, DHT22_PIN, 0);   
	delay(18000);   
	HAL_GPIO_WritePin (DHT22_PORT, DHT22_PIN, 1);  
	delay (30); 
	Set_Pin_Input(DHT22_PORT, DHT22_PIN); 
}

uint8_t DHT22_Rec_Response(void){
	Set_Pin_Input(DHT22_PORT, DHT22_PIN);
	uint8_t response = 0;
	if(!(HAL_GPIO_ReadPin(DHT22_PORT,DHT22_PIN))){
		delay(80);
		if(HAL_GPIO_ReadPin(DHT22_PORT,DHT22_PIN)){
			response = 1; //DHT OK
		}
		else{
			response = 0; //DHT FALSE
		}
	}
	while((HAL_GPIO_ReadPin(DHT22_PORT,DHT22_PIN)));
	return response;
}

uint8_t DHT22_Read_byte(void){
	uint8_t value = 0;
	for(int i=0; i<8; i++){
		while(!(HAL_GPIO_ReadPin(DHT22_PORT,DHT22_PIN)));
		delay(40);
		if(HAL_GPIO_ReadPin(DHT22_PORT,DHT22_PIN)){
			value |= (1<<(7-i));
		}
		else{
			value &= ~(1<<(7-i));
		}
		while((HAL_GPIO_ReadPin(DHT22_PORT,DHT22_PIN)));
	}
	return value;
}

void DHT22_GetValue(float *temp, float *hum){
	DHT22_Send_Request();
	if(DHT22_Rec_Response()){
		int Hum_byte_1 = DHT22_Read_byte();
		int Hum_byte_2 = DHT22_Read_byte();
		int Tem_byte_1 = DHT22_Read_byte();
		int Tem_byte_2 = DHT22_Read_byte();
		int Checksum_byte = DHT22_Read_byte();
		if (Checksum_byte == (uint8_t)(Hum_byte_1 + Hum_byte_2 + Tem_byte_1 + Tem_byte_2)) {
			uint16_t TEM = ((Tem_byte_1<<8)|Tem_byte_2);
			uint16_t RH = ((Hum_byte_1<<8)|Hum_byte_2);
			
			*temp = (float) (TEM/10.0);
			*hum = (float) (RH/10.0);
		}
		else {
		//error code
    *temp = 1111; 
    *hum = 1111;
		}
	}
	else{
		//error code
		*temp = 1111; 
		*hum = 1111;
	}
}

