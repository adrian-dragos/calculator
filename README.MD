# Calculator 

A small copy and implementation of a calculator according to requirments.


## Requirements
**Goal:** To be able to use stack to evaluate a compound expression 
 
**Task:**
Use the stack to evaluate arithmetic expressions. 
The program will be tested with compound expressions with multiple operators and parentheses. For simplicity assume that the operands are integers, and the operators are of four types: +, -, *, /. 
Catch all the errors that you can find. 
 
**input:** (11 + 18) * 20 - 2

**output:** 578 

![Project screenshot](CalculatorRequrimentImage.png)

## Implementation

I observed that google calculator does not allow to insert invalid charachters. For example if there is not an opened round bracket, it won't allow to type an closing round bracket. Therfore, here is a state machine that shows what I discovered it allows you to do. Also, it does not allow to enter spaces or other letters that don't have meaning. It allowes to enter 'e'  witch stands for Euler's number, but it does not allow to enter 'm'. 


![Project screenshot](CalculatorInputStateMachine.png)