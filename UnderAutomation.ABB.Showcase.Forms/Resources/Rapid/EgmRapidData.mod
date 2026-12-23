MODULE EgmRapidData
    ! Exchange of values between the PC and RAPID during a joint guidance (EGM).
    ! Needs RobotWare 6.14 or later, or RobotWare 7.7 or later.
    !
    ! Values sent by the PC, in egmFromPc:
    !   1 and 2: free values, this program sends them back
    !   3: write 1 to end the guidance
    ! Values sent to the PC, in egmToPc:
    !   1: counter, one more every 0.1 s
    !   2 and 3: the values 1 and 2 received from the PC
    !
    ! Load only one of the EGM example modules at a time: they use the same names.

    ! ---------- Connection settings ----------
    ! Name of the UDP Unicast device in the system parameters (topic Communication).
    ! It holds the IP address of the PC and the UDP port that the PC opens (6510 by default).
    CONST string egmDevice:="UCdevice";
    ! Name of the External Motion Interface Data (topic Motion). "default" always exists.
    CONST string egmProfile:="default";
    ! Longest time without an answer from the PC, in seconds
    CONST num egmCommTimeout:=2;

    ! ---------- Motion settings, see EgmJointGuidance ----------
    CONST num egmSampleRate:=4;
    CONST num egmMaxSpeed:=20;
    CONST num egmMaxDistance:=45;
    CONST egm_minmax egmWindow:=[-0.1,0.1];
    CONST num egmHoldTime:=60;

    ! ---------- Exchanged values: persistent arrays of dnum, 40 values at most ----------
    PERS dnum egmToPc{40}:=[0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
        0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0];
    PERS dnum egmFromPc{40}:=[0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
        0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0];

    VAR egmident egmId;
    VAR intnum exchangeTimer;
    VAR bool endRequested;

    PROC main()
        endRequested:=FALSE;
        WHILE NOT endRequested DO
            GuideWithData;
        ENDWHILE
        TPWrite "EGM: end requested by the PC";
    ENDPROC

    PROC GuideWithData()
        VAR jointtarget startPos;

        ! EGM starts from a fine point. This move goes to the current position.
        startPos:=CJointT();
        MoveAbsJ startPos\NoEOffs,v100,fine,tool0;

        ! Forget the end requested during a previous guidance
        egmFromPc{3}:=0;

        EGMReset egmId;
        EGMGetId egmId;
        EGMSetupUC ROB_1,egmId,egmProfile,egmDevice\Joint\CommTimeout:=egmCommTimeout;

        ! The two arrays are exchanged with the PC in each message.
        ! A signal can be exchanged too: add \DOtoSensor:=myOutput and \DIfromSensor:=myInput after
        ! \WObj:=wobj0, with a digital output and a digital input of the I/O configuration.
        EGMActJoint egmId\Tool:=tool0\WObj:=wobj0
            \DataToSensor:=egmToPc\DataFromSensor:=egmFromPc
            \J1:=egmWindow\J2:=egmWindow\J3:=egmWindow
            \J4:=egmWindow\J5:=egmWindow\J6:=egmWindow
            \SampleRate:=egmSampleRate
            \MaxPosDeviation:=egmMaxDistance\MaxSpeedDeviation:=egmMaxSpeed;

        ! EGMRunJoint keeps the program busy until the guidance ends. A timer interrupt uses the
        ! values in the meantime.
        IDelete exchangeTimer;
        CONNECT exchangeTimer WITH ExchangeValues;
        ITimer 0.1,exchangeTimer;

        EGMRunJoint egmId,EGM_STOP_HOLD\J1\J2\J3\J4\J5\J6
            \CondTime:=egmHoldTime\RampInTime:=0.5;

        IDelete exchangeTimer;
        EGMReset egmId;
    ERROR
        IF ERRNO=ERR_UDPUC_COMM THEN
            ! The PC does not answer. The robot is stopped: free the identity, then try again.
            TPWrite "EGM: no answer from the PC, new try";
            IDelete exchangeTimer;
            EGMReset egmId;
            WaitTime 1;
            RETURN;
        ENDIF
        ! Any other error stops the program with its message
        IDelete exchangeTimer;
        RAISE;
    ENDPROC

    ! Runs every 0.1 s during the guidance
    TRAP ExchangeValues
        egmToPc{1}:=egmToPc{1}+1;
        egmToPc{2}:=egmFromPc{1};
        egmToPc{3}:=egmFromPc{2};
        IF egmFromPc{3}=1 AND NOT endRequested THEN
            ! The robot stays where it is, and EGMRunJoint ends
            endRequested:=TRUE;
            EGMStop egmId,EGM_STOP_HOLD;
        ENDIF
    ENDTRAP
ENDMODULE
