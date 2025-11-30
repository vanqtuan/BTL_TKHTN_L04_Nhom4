/* vim: set ai et ts=4 sw=4: */
#ifndef __LCD_TFT_FONT_H
#define __LCD_TFT_FONT_H

#include <stdint.h>

typedef struct {
    const uint8_t width;
    uint8_t height;
    const uint16_t *data;
} FontDef;


extern FontDef Font_7x10;
extern FontDef Font_11x18;
extern FontDef Font_16x26;

#endif // __FONTS_H__
