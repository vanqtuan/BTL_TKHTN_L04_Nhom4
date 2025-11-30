#ifndef SHARP_GP2Y1014_H
#define SHARP_GP2Y1014_H

#include "stm32f1xx_hal.h"
#include "stm32f1xx_hal_gpio.h"

#define GP2Y1014_PORT          GPIOA
#define GP2Y1014_CONTROL_PIN   GPIO_PIN_3
#define GP2Y1014_DATA_PIN      GPIO_PIN_2


extern TIM_HandleTypeDef htim3;
extern ADC_HandleTypeDef hadc1;


int GP2Y1014_Read(void);
void GP2Y1014_Getvalue(float *dust);

#endif