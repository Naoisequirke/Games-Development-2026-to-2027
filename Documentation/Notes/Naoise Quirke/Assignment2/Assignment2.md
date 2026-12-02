#Assignment 2 

##Scene: Assets/Naoise Quirke/Assignment2/Scene/NQ_Assignment 2. 

#####Prefabs: Button.

#####Methods: Clicked(), SetPosition(), SetColor(), setAction().

Description: I want to make a prefab of a button which when a specific key on the keyboard is pressed e.g. F, then the method Clicked() should activate and preform an command e.g. printing to the console that the words 'Command successful'.

Testing instructions: When you play the scene in Assignment 2, click on the preexisting button. it will print the message 'Did a thing' and change color to purple for as long as it is pressed.
Pressing 'K' on your keyboard will instantiate another button to the scene.
Pressing 'Q' will cause all buttons in the scene to change size.
Pressing 'R' will cause all buttons in the scene to go to a specific point of the screen.

In the 'NQ_ButtonManager' script, you can change the color, position, and print of the new instantiated buttons.

You can change the color of the new buttons by taking out 'blue' in SetColor() and replace it with a color of your choosing.

Same can be done for positioning of the newly instantiated button by taking out Random.Range(0, 500),Random.Range(0,500)) and putting in positons of your choice.

You can change the print out of the button by taking out 'Did my thing' in the print of DidYourThing().
