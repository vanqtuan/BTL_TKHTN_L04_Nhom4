#ifndef __LCD_TFT_ST7735S_H
#define __LCD_TFT_ST7735S_H

#ifdef __cplusplus
extern "C" {
#endif

#include "stm32f1xx_hal.h"
#include "stm32f1xx_hal_gpio.h"
#include "stm32f1xx_hal_spi.h"
#include "LCD_TFT_ST7735s.h"
#include "LCD_TFT_font.h"

/*======================= LCD TFT ST7735 DEFINITIONS =======================*/
/*
   LCD_TFT_CtrlPort : GPIOB
   LCD_TFT_RST      : GPIO_PIN_0
   LCD_TFT_DC       : GPIO_PIN_1
   LCD_TFT_CS       : GPIO_PIN_10
*/

/*============================= LCD DIMENSIONS =============================*/
#define LCD_WIDTH   128
#define LCD_HEIGHT  160
/*=========================== GENERAL-PURPOSE FUNCTION ==========================*/
void LCD_TFT_CMD(uint8_t cmd);
void LCD_TFT_Data(uint8_t data);
void LCD_TFT_Data16(uint16_t data);
void LCD_TFT_Set_Pos(uint16_t Xstart, uint16_t Xend, uint16_t Ystart, uint16_t Yend);
void LCD_TFT_Clear_all();
void LCD_TFT_Fulldisplay(uint16_t color);
void LCD_TFT_Init(void);
/*=========================== EXTENDED FUNCTION ==========================*/
void LCD_TFT_Print_Pixel(uint8_t x, uint8_t y, uint16_t color);
void LCD_TFT_Print_Char(uint8_t x, uint8_t y, char CH, const FontDef font, uint16_t color, uint16_t background);
void LCD_TFT_Print_String(uint8_t x, uint8_t y, const char* str, const FontDef font, uint16_t color, uint16_t background);
void LCD_TFT_Print_Float(uint8_t x, uint8_t y, float num,uint8_t precision, FontDef font, uint16_t color, uint16_t background);
void LCD_TFT_Print_Image(uint8_t x, uint8_t y, uint8_t w, uint8_t h, const uint8_t* data);

/*===========================BTL_TKHTN FUNCTION ==========================*/
void LCD_TFT_Homescreen();
void LCD_TFT_Startscreen();
void LCD_TFT_BT_Connected();
void LCD_TFT_BT_Disconnected();
void LCD_TFT_Display_Temp(float Temp);
void LCD_TFT_Display_Hum(float Hum);
void LCD_TFT_Display_Dust(float Dust);
#ifdef __cplusplus
}
#endif

#endif /* __LCD_TFT_ST7735S_H */