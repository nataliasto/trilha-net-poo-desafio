using DesafioPOO.Models;

Smartphone smartphoneIphone = new Iphone("12345678", "XS", "121212", 128);

Console.WriteLine("Usando o Iphone:");
smartphoneIphone.Ligar();
smartphoneIphone.ReceberLigacao();
smartphoneIphone.InstalarAplicativo("WhatsApp");

Smartphone smartphoneNokia = new Nokia("98765432", "C20", "34343434", 64);

Console.WriteLine("Usando o Nokia:");
smartphoneNokia.Ligar();
smartphoneNokia.ReceberLigacao();
smartphoneNokia.InstalarAplicativo("Facebook");