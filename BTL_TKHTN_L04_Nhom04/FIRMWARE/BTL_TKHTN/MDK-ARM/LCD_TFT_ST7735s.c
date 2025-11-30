#include "stm32f1xx_hal.h"
#include "stm32f1xx_hal_gpio.h"
#include "stm32f1xx_hal_spi.h"
#include "LCD_TFT_ST7735s.h"
#include "LCD_TFT_font.h"
#include "HCMUT_logo.h"
#include <stdio.h>
#include <math.h>
#include <string.h>


#define LCD_TFT_CtrlPort GPIOB
#define LCD_TFT_RST GPIO_PIN_0 
#define LCD_TFT_DC GPIO_PIN_1	 
#define LCD_TFT_CS GPIO_PIN_10 
#define LCD_CMD_EndCMDList 0xFF
/*------------- DEFINE COLOR ----------------*/
#define Tempcolor 0xe8e5
#define Humcolor 0x2c1c
#define Dustcolor 0x8288
#define Blackcl 0x0000
#define Whitecl 0xffff


extern SPI_HandleTypeDef hspi1;
static const uint8_t LCD_TFT_InitCMDList[]={
//Command		Length		Data
	0xB1,			0x03,			0x01,0x2C,0x2D,
	0xB2,			0x03,			0x01,0x2C,0x2D,
	0xB3,			0x06,			0x01,0x2C,0x2D,0x01,0x2C,0x2D,
	0xB4,			0x01,			0x07,
	0xC0,			0x03,			0xA2,0x02,0x84,
	0xC1,			0x01,			0xC5,
	0xC2,			0x02,			0x0A,0x00,
	0xC3,			0x02,			0x8A, 0x2A,
	0xC4,			0x02,			0x8A,0xEE,
	0xC5,			0x01,			0x0E,
	0xE0,			0x10,			0x02, 0x1c, 0x07, 0x12, 0x37, 0x32, 0x29, 0x2d, 0x29, 0x25, 0x2B, 0x39, 0x00, 0x01, 0x03, 0x10,
	0xE1,			0x10,			0x03, 0x1d, 0x07, 0x06, 0x2E, 0x2C, 0x29, 0x2D, 0x2E, 0x2E, 0x37, 0x3F, 0x00, 0x00, 0x02, 0x10,
	0x36,			0x01,			0xC0,
	0x3A, 		0x01,			0x05,
	0x20,			0x00,
	LCD_CMD_EndCMDList,LCD_CMD_EndCMDList
};

/*-------------------------- General-purpose function --------------------------------------*/
void LCD_TFT_CMD(uint8_t cmd){
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_CS,0);
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_DC,0);
	HAL_SPI_Transmit(&hspi1,&cmd,1,HAL_MAX_DELAY);
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_CS,1);
}

void LCD_TFT_Data(uint8_t data){
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_CS,0);
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_DC,1);
	HAL_SPI_Transmit(&hspi1,&data,1,HAL_MAX_DELAY);
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_CS,1);
}

void LCD_TFT_Data16(uint16_t data){
	uint8_t data8[2];
	data8[1] = data &0xFF;
	data8[0] = data>>8 & 0xFF;

	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_CS,0);
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_DC,1);
	HAL_SPI_Transmit(&hspi1,data8,2,HAL_MAX_DELAY);
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_CS,1);

}
void LCD_TFT_Set_Pos(uint16_t Xstart, uint16_t Xend, uint16_t Ystart, uint16_t Yend){
	//Column Adress Set
	LCD_TFT_CMD(0x2A);
	LCD_TFT_Data16(Xstart);	//param 1&2
	LCD_TFT_Data16(Xend);		//param 3&4
	
	//Row Adress Set
	LCD_TFT_CMD(0x2B);
	LCD_TFT_Data16(Ystart);	//param 1&2
	LCD_TFT_Data16(Yend);		//param 3&4
}
void LCD_TFT_Clear_all(){
	LCD_TFT_Set_Pos(0,128,0,168);
	LCD_TFT_CMD(0x2C);
	for(int i=0;i<128*160;i++){
  	LCD_TFT_Data16(Blackcl);
	}

}
void LCD_TFT_SendCMDList(const uint8_t* CMDList){
	uint8_t cmd = 0;
	uint8_t length = 0;
	
	while(1){
		cmd = *CMDList++;
		length = *CMDList++;
		if(cmd == LCD_CMD_EndCMDList){
			break;
		}
		else{
			LCD_TFT_CMD(cmd);
			for(int i=0; i<length; i++){
				LCD_TFT_Data(*CMDList++);
			}
		}
	}
	
}
void LCD_TFT_Init(void){
	//Hardware reset
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_RST,0);
	HAL_Delay(50);
	HAL_GPIO_WritePin(LCD_TFT_CtrlPort,LCD_TFT_RST,1);
	HAL_Delay(200);
	//Sofware reset
	LCD_TFT_CMD(0x01); 
	HAL_Delay(150);
	//Sleep out
	LCD_TFT_CMD(0x11); 
	HAL_Delay(400);
	
	LCD_TFT_SendCMDList(LCD_TFT_InitCMDList);

	//PosSet
	LCD_TFT_Set_Pos(0,127,0,159);
	//Display on
	LCD_TFT_CMD(0x29);

	HAL_Delay(500);

}
/*-------------------------- Extended Funtion --------------------------------------*/
void LCD_TFT_Fulldisplay(uint16_t color){
	LCD_TFT_CMD(0x2C);
	for(int i=0;i<128*160;i++){
  	LCD_TFT_Data16(color);
	}
}
void LCD_TFT_Print_Pixel(uint8_t x, uint8_t y, uint16_t color){
	if(x>=128 || y>=160){
		return;	
	}
	LCD_TFT_Set_Pos(x,x+1,y,y+1);
	LCD_TFT_CMD(0x2C);
	LCD_TFT_Data16(color);
}
void LCD_TFT_Print_Char(uint8_t x, uint8_t y, char CH, FontDef font, uint16_t color, uint16_t background){
	uint16_t pixelData;
	
	for(int i=0;i<font.height;i++){
		pixelData = font.data [(CH - 32)*font.height + i];
		for(int j=0; j<font.width;j++){
			if((pixelData << j)&0x8000){
				LCD_TFT_Print_Pixel(x+j,y+i,color);
			}
			else{
				LCD_TFT_Print_Pixel(x+j,y+i,background);
			}
		}
	}
}
void LCD_TFT_Print_String(uint8_t x, uint8_t y, const char* str, FontDef font, uint16_t color, uint16_t background){
	while(*str){
		LCD_TFT_Print_Char(x,y,*str,font,color,background);
		x+= font.width;
		str++;
	}

}
void LCD_TFT_Print_Float(uint8_t x, uint8_t y, float num, uint8_t precision, FontDef font, uint16_t color, uint16_t background){
	char buffer[20];
  char fmt[10];

  sprintf(fmt, "%%.%df", precision);
  sprintf(buffer, fmt, num);
  int len = strlen(buffer);
  while (len > 0 && buffer[len - 1] == '0') {
		buffer[--len] = '\0';
  }
  if (len > 0 && buffer[len - 1] == '.') {
    buffer[--len] = '\0';
  }
  LCD_TFT_Print_String(x, y, buffer, font, color, background);
}
void LCD_TFT_Print_Image(uint8_t x, uint8_t y, uint8_t w, uint8_t h, const uint8_t* data){
	if((x >= 128)||(y >= 160)) return;
	if((x + w - 1) >= 128) return;
	if ((y + h - 1) >= 160) return;
	
	LCD_TFT_Set_Pos(x,x+w-1,y,y+h-1);
	LCD_TFT_CMD(0x2C); 
	for(int i = 0; i < (2*w*h) ; i++){
		LCD_TFT_Data(data[i]);
	}
}


/*-------------------------- BTL_TKHTN Function --------------------------------------*/


void LCD_TFT_Startscreen(){
	LCD_TFT_Clear_all();
	LCD_TFT_Print_Image(40,20,50,50,(uint8_t*) gImage_HCMUT_logo);
	LCD_TFT_Print_String(30,95,"HCMUT-2025",Font_7x10,Whitecl,Blackcl);
	
}
void LCD_TFT_Homescreen(){
	LCD_TFT_Clear_all();
	LCD_TFT_Print_String(5,4,"Temprature",Font_7x10,Whitecl,Tempcolor);
	LCD_TFT_Print_Char(106,22,'o',Font_7x10,Tempcolor,Blackcl);
	LCD_TFT_Print_Char(113,23,'C',Font_11x18,Tempcolor,Blackcl);
	
	LCD_TFT_Print_String(5,53,"Humidity",Font_7x10,Blackcl,Humcolor);
	LCD_TFT_Print_Char(113,73,'%',Font_11x18,Humcolor,Blackcl);
	
	LCD_TFT_Print_String(5,103,"Dust",Font_7x10,Whitecl,Dustcolor);
	LCD_TFT_Print_String(76,123,"ug/m",Font_11x18,Dustcolor,Blackcl);
	LCD_TFT_Print_Char(120,120,'3',Font_7x10,Dustcolor,Blackcl);

	
	LCD_TFT_Print_String(5,150,"BT Status: ",Font_7x10,Whitecl,Blackcl);
}
void LCD_TFT_BT_Connected(){

	LCD_TFT_Print_Char(80,150,'*',Font_7x10,0x2684,Blackcl);
	
}
void LCD_TFT_BT_Disconnected(){
	LCD_TFT_Print_Char(80,150,'*',Font_7x10,0xf800,Blackcl);
	
}

void LCD_TFT_Display_Temp(float Temp){
	LCD_TFT_Print_Float(11,25,Temp,2,Font_11x18,Tempcolor,Blackcl);
}
void LCD_TFT_Display_Hum(float Hum){
	LCD_TFT_Print_Float(11,75,Hum,2,Font_11x18,Humcolor,Blackcl);
}
void LCD_TFT_Display_Dust(float Dust){
	LCD_TFT_Print_Float(11,125,Dust,2,Font_11x18,Dustcolor,Blackcl);
}




