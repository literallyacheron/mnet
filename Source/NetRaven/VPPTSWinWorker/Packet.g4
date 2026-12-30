grammar Packet;

prog      : packet EOF ;

packet    : KEY VER '!' RESPC nominator nominator nominator nominator nominator ;

nominator : CLASS ('|' PKARG '|')?
          | CONT
          ;

KEY : '!!' AN4 AN4 AN4 ;
fragment AN  : [A-Za-z0-9_\-] ;
fragment AN4 : AN AN AN AN ;
VER   : '0' [xX] [0-9a-fA-F]+ ;
RESPC : [0-9] [0-9] [0-9] [A-Z] ;
PKARG : [A-Z] [0-9] [a-z] ;
CLASS : '$' [A-Za-z]+ ;
CONT  : CLASS '>' [A-Za-z0-9_\-]+ ;
WS    : [ \t\r\n]+ -> skip ;