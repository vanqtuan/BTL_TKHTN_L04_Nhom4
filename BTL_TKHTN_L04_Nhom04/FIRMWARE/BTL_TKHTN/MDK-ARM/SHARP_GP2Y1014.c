#include "stm32f1xx_hal.h"
#include "stm32f1xx_hal_gpio.h"
#include "SHARP_GP2Y1014.h"

#define GP2Y1014_PORT GPIOA
#define GP2Y1014_CONTROL_PIN GPIO_PIN_3
#define GP2Y1014_DATA_PIN GPIO_PIN_2

extern TIM_HandleTypeDef htim3;
extern ADC_HandleTypeDef hadc1;

static void delay (uint16_t time){
	__HAL_TIM_SetCounter(&htim3,0);
	while((__HAL_TIM_GetCounter(&htim3))<time);
}

int ADC_VAL = 0;
float	voltage = 0;
float temp = 0;
	
int GP2Y1014_Read(){
	HAL_GPIO_WritePin(GP2Y1014_PORT,GP2Y1014_CONTROL_PIN,0);
	delay(280);
	HAL_ADC_Start(&hadc1);
	ADC_VAL = HAL_ADC_GetValue(&hadc1);
	delay(40);
	HAL_GPIO_WritePin(GP2Y1014_PORT,GP2Y1014_CONTROL_PIN,1);
	delay(9680);
	return ADC_VAL;
}
void GP2Y1014_Getvalue(float *dust){
	voltage = 0;
	for(int i =0 ; i<10; i++){
		voltage += (float)GP2Y1014_Read()* 3.3/4095.0;
	}
	voltage/= 10;
	temp = 0.175*voltage - 0.04;
	if(temp <= 0) *dust = 0;
	else if(temp >=0.5) * dust = 0.5*1000;
	else *dust= temp * 1000;
}