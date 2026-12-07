7.4 + 7.5 
Vi har tilføjet PreDec og PreInc til linje 26 og 27 af Absyn.fs
Vi har også tilføjet dem i CPar.fsy linje 138-139 og CLex.fsl linje 78-79
Så har vi gjort så vores eval metode i Interp.fs kan håndtere dem. Linje 198-207

8.1
Ex 03:

  [LDARGS 1; 
  CALL (1, "L1"); //read argument
   STOP;          
    Label "L1";   
     INCSP 1;     //grow stack by 1
      GETBP;      //get base pointer
       CSTI 1;    //push 1 to stack
        ADD;      //add to øverste på stacken, i det her tilfælde 1 + BP
         CSTI 0;  //push 0 til stacken
          STI;    //gemmer værdien
          INCSP -1; vb //shrink stack
           GOTO "L3"; //her går vi til et andet sted i koden
   Label "L2";    
    GETBP;        //get base pointer
     CSTI 1;      // push 1
      ADD;        // need i say more
       LDI;       //dereference
        PRINTI;   //print the value
         INCSP -1; //shrink stack
          GETBP;   //get base pointer
           CSTI 1; //push 1
            ADD;   //tilføjer 1 til base pointer
            GETBP; //get base pointer
             CSTI 1; //push 1
              ADD;  //tilføjer igen 1 til bp
               LDI;  //dereference
                CSTI 1; //push 1
                 ADD; //tilføjer igen igen
   STI;
    INCSP -1; //shrink stack
     INCSP 0; //80i76ioyilllk3hbn kh kitty
   Label "L3"; //goto sender os herned
    GETBP; //get base pointer
     CSTI 1; //1
      ADD;    //tilføjer
       LDI;    //dereference
        GETBP;   //get base pointer
         CSTI 0;  //0
          ADD;   //tilføjer
           LDI;   //dereference
            LT;  //"less than" sammenligning
             IFNZRO "L2"; //hvis returværdien af L2 ikke er 0
              INCSP -1; //shrink stack
               RET 0] //returnerer 0?

ex 05:
  [LDARGS 1;
   CALL (1, "L1");
    STOP;
     Label "L1";
      INCSP 1;
       GETBP;
        CSTI 1;
         ADD;
   GETBP;
    CSTI 0;
     ADD;
      LDI;
       STI;
        INCSP -1;
         INCSP 1;
          GETBP;
           CSTI 0;
            ADD;
             LDI;
   GETBP;
    CSTI 2;
     ADD;
      CALL (2, "L2");
       INCSP -1;
        GETBP;
         CSTI 2;
          ADD;
           LDI;
   PRINTI;
    INCSP -1;
     INCSP -1;
      GETBP;
       CSTI 1;
        ADD;
         LDI;
          PRINTI;
           INCSP -1;
   INCSP -1;
    RET 0;
     Label "L2";
      GETBP;
       CSTI 1;
        ADD;
         LDI; 
   GETBP; 
   CSTI 0; 
   ADD;
   LDI; 
   GETBP; 
   CSTI 0; 
   ADD; 
   LDI; 
   MUL; 
   STI; 
   INCSP -1; 
   INCSP 0; 
   RET 1]

   8.3
   Comp.fs linje 174-175


   8.4
   ex08.c:
    Det her program er meget langsommere, fordi det skal lave en masse arithmetic på indeks og base pointer,
    i modsætning til et program der bare siger 1+1+1+1+1+1 (...) og ikke rykker rundt på nogle værdier.

   ex13.c:

   [LDARGS 1;
    CALL (1, "L1");
     STOP;
      Label "L1";
       INCSP 1;
        GETBP;
         CSTI 1;
          ADD;
   CSTI 1889;
    STI;
     INCSP -1;
      GOTO "L3";
       Label "L2";
        GETBP;
         CSTI 1;
          ADD;
           GETBP;
   CSTI 1;
    ADD;
     LDI;
      CSTI 1;
       ADD;
        STI;
         INCSP -1;
          GETBP;
           CSTI 1;
            ADD;
             LDI;
   CSTI 4;
    MOD;
     CSTI 0;
      EQ;
       IFZERO "L7";  <-----Conditional (de her 4 linjer tjekker om det, der er 
                    på stacken modulo 4 er = 0, og hvis det er, hopper vi ned til L7)
        GETBP;
         CSTI 1;
          ADD;
           LDI; 
           CSTI 100;
   MOD;
    CSTI 0;
     EQ;
      NOT;
       IFNZRO   <----------Også en conditional
        "L9";
         GETBP;
          CSTI 1;
           ADD;
            LDI;
             CSTI 400;
              MOD;
   CSTI 0;
    EQ;
     GOTO "L8"; 
   Label "L9"; 
   CSTI 1;
    Label "L8";
     GOTO "L6";
   Label "L7";
    CSTI 0;
     Label "L6";
      IFZERO "L4";   <---Conditional
       GETBP;
        CSTI 1;
         ADD;
          LDI;
   PRINTI;
    INCSP -1;
     GOTO "L5";
      Label "L4";
       INCSP 0;
        Label "L5";
         INCSP 0;
   Label "L3";
    GETBP;
     CSTI 1;
      ADD;
       LDI;
        GETBP;
         CSTI 0;
          ADD;
           LDI;
            LT;  <--- svarer til "y < n" linjen i c-koden
   IFNZRO "L2";
    INCSP -1;
     RET 0]

