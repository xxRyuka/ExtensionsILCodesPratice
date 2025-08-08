// See https://aka.ms/new-console-template for more information
using System;
using System.Reflection;
using Extensions;
string message = "hello world";

message.PrintUpper();

message.ToUpper();

int number = 5;

number.addPlus(); // ekrana 15 yazdiracak 

// IL Code for Message.PrintUpper() method call

// // [5 1 - 5 32]
// IL_0000: ldstr        "hello world"    
// IL_0005: stloc.0      // message
//
// // [8 1 - 8 22]
// IL_0006: ldloc.0      // message
// IL_0007: call         void Extensions.MyExtensions::PrintUpper(string)
// IL_000c: nop
// IL_000d: ret


// IL Code for number.addPlus() method call

// // [11 1 - 11 16]
// IL_0014: ldc.i4.5
// IL_0015: stloc.1      // number
//
// // [13 1 - 13 18]
// IL_0016: ldloc.1      // number
// IL_0017: call         void Extensions.MyExtensions::addPlus(int32)
// IL_001c: nop
// IL_001d: ret
