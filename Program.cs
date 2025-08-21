using DesafioPOO.Models;

// Teste com Nokia
Nokia nokia = new Nokia("81999999999", "Nokia Tijolão", "123456789012345", 1);
nokia.Ligar();
nokia.ReceberLigacao();
nokia.InstalarAplicativo("Snake");

// Teste com Iphone
Iphone iphone = new Iphone("81988888888", "iPhone 16", "987654321098765", 128);
iphone.Ligar();
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Instagram");