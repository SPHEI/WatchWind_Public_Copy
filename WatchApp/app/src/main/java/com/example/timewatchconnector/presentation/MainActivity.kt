package com.example.timewatchconnector.presentation

import androidx.compose.runtime.*
import android.os.Bundle
import android.util.Log
import android.view.WindowManager
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.core.splashscreen.SplashScreen.Companion.installSplashScreen
import androidx.compose.foundation.background
import androidx.compose.foundation.focusable
import androidx.compose.foundation.gestures.detectDragGestures
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.absoluteOffset
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.focus.FocusRequester
import androidx.compose.ui.focus.focusRequester
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.hapticfeedback.HapticFeedbackType
import androidx.compose.ui.input.pointer.pointerInput
import androidx.compose.ui.input.rotary.onRotaryScrollEvent
import androidx.compose.ui.platform.LocalHapticFeedback
import androidx.compose.ui.unit.dp
import androidx.wear.compose.material.Button
import androidx.wear.compose.material.CircularProgressIndicator
import androidx.wear.compose.material.MaterialTheme
import androidx.wear.compose.material.Text
import com.example.timewatchconnector.presentation.theme.TimeWatchConnectorTheme
import kotlinx.coroutines.delay
import kotlin.math.PI
import kotlin.math.atan2
import kotlin.math.sqrt

/**
 * This is the main class of the program. It handles the graphics and user input.
 * Additionally, it creates ConnectionManager, starts it, and passes necessary information onto it.
 */
class MainActivity : ComponentActivity() {

    /**
     * Stores the information on which screen of the application should be displayed.
     */
    val currentScreen: MutableState<String> = mutableStateOf("load")
    /**
     * Contains information whether the player has selected an in-game object or not.
     */
    val objectSelected: MutableState<Boolean> = mutableStateOf(false)
    /**
     * Signals the ConnectionManager to send a message to the game to select an object.
     */
    val sendShoot: MutableState<Boolean> = mutableStateOf(false)
    /**
     * Signals the ConnectionManager to send a message to the game to deselect an object.
     */
    val sendCancel: MutableState<Boolean> = mutableStateOf(false)
    /**
     * Stores the currently selected point in the timeline (normalized from 0 to 1).
     */
    val time: MutableFloatState = mutableFloatStateOf(0f)
    /**
     * Contains the message that should be currently displayed on the loading screen.
     */
    val loadingMessage: MutableState<String> = mutableStateOf("Loading")
    /**
     * An instance of the ConnectionManager class.
     */
    val connectionManager: ConnectionManager = ConnectionManager(currentScreen, objectSelected, sendShoot, sendCancel, time, loadingMessage)

    /**
     * Called when the application starts up.
     * Sets the flag to keep the screen on during play and sets the App function as the content of the application.
     *
     * @param savedInstanceState If the activity is being re-initialized after previously being
     * shut down then this Bundle contains the data it most recently supplied in
     * onSaveInstanceState(Bundle). Otherwise it is null.
     */
    override fun onCreate(savedInstanceState: Bundle?) {
        installSplashScreen()

        super.onCreate(savedInstanceState)

        setTheme(android.R.style.Theme_DeviceDefault)

        window.addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON)

        setContent {
            App()
        }
    }

    /**
     * Called when the application quits.
     * Calls the destroy function in connectionManager, and clears the flag to keep the screen on during play.
     */
    override fun onDestroy() {
        Log.d("WatchConnectorr", "Quitting")
        connectionManager.destroy()
        super.onDestroy()
        window.clearFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON)
    }

    /**
     * Uses TimeScreen and LoadScreen to display GUI based on the currentScreen variable.
     */
    @Composable
    fun App() {
        when (currentScreen.value) {
            "home" -> TimeScreen()
            "load" -> LoadScreen()
        }
    }
    /**
     * Displays the main window of the app and handles user input.
     * If objectSelected is false, it displays a single button that can be used to select an object.
     *  Otherwise it displays a button that can be used to cancel the selection, alongside a slider that can be used to select the desired point in the timeline.
     */
    @Composable
    fun TimeScreen() {
        val haptic = LocalHapticFeedback.current
        val focusRequester = remember { FocusRequester() }
        var touching = remember { false }

        TimeWatchConnectorTheme {
            Box(
                modifier = Modifier
                    .fillMaxSize()
                    .background(MaterialTheme.colors.background)
                    .pointerInput(Unit) {
                        detectDragGestures(
                            onDragStart = { if(objectSelected.value){haptic.performHapticFeedback(HapticFeedbackType.LongPress) }},
                            onDrag = { change, _ ->
                                if(objectSelected.value) {
                                    val boxSize = size
                                    val center = Offset(boxSize.width / 2f, boxSize.height / 2f)
                                    val touchPoint = change.position
                                    val angle =
                                        atan2(touchPoint.y - center.y, touchPoint.x - center.x)
                                    val distance =
                                        sqrt((touchPoint.x - center.x) * (touchPoint.x - center.x) + (touchPoint.y - center.y) * (touchPoint.y - center.y))
                                    // Convert angle (-PI..PI) to progress (0..1)
                                    var newProgress = ((angle + PI) / (2 * PI)).coerceIn(0.0, 1.0)

                                    if ((newProgress !in 0.68f..0.81f) && (distance > 120f || touching)) {
                                        newProgress += 0.25f
                                        if (newProgress > 1.0f) {
                                            newProgress -= 1.0f
                                        }
                                        newProgress =
                                            ((newProgress - 0.068) / (0.929 - 0.068)).coerceIn(
                                                0.0,
                                                1.0
                                            )
                                        Log.d("RotaryInput", newProgress.toString())


                                        if (time.floatValue.toString()[2] != newProgress.toString()[2]) {
                                            haptic.performHapticFeedback(HapticFeedbackType.TextHandleMove)
                                        }
                                        time.floatValue = newProgress.toFloat()
                                    }
                                    if (distance > 120f) {
                                        touching = true
                                    }
                                }
                            },
                            onDragEnd = {
                                if(objectSelected.value) {
                                    Log.d("RotaryInput", "No more touchy")
                                    touching = false
                                }
                            },
                            onDragCancel = {
                                if(objectSelected.value) {
                                    Log.d("RotaryInput", "No more touchy")
                                    touching = false
                                }
                            }
                        )
                    }
                    .onRotaryScrollEvent { event ->
                        if(objectSelected.value) {
                            Log.d("RotaryInput", "ScrollEvent: ${event.verticalScrollPixels}")
                            if (event.verticalScrollPixels > 0) {
                                time.floatValue += 0.01f
                                if (time.floatValue > 1) {
                                    time.floatValue= 1f
                                }
                            } else if (event.verticalScrollPixels < 0) {
                                time.floatValue -= 0.01f
                                if (time.floatValue < 0) {
                                    time.floatValue = 0f
                                }
                            }

                            haptic.performHapticFeedback(HapticFeedbackType.TextHandleMove)
                        }
                        true
                    }
                    .focusRequester(focusRequester)
                    .focusable(),
                contentAlignment = Alignment.Center
            ) {
                if(objectSelected.value) {
                    CircularProgressIndicator(
                        progress = time.floatValue.coerceIn(0.001f, 1f),
                        modifier = Modifier
                            .fillMaxSize(.9f), // Adjust ring size
                        strokeWidth = 30.dp,
                        startAngle = 120f,
                        endAngle = 420f
                    )
                    Text(
                        text = "Time: " + time.floatValue.toString(),
                        color = MaterialTheme.colors.secondary,
                        modifier = Modifier.absoluteOffset(0.dp, 70.dp)
                    )
                    Button(
                        onClick = {
                            haptic.performHapticFeedback(HapticFeedbackType.LongPress)
                            sendCancel.value = true
                        },
                        shape = CircleShape,
                        modifier = Modifier.size(100.dp)

                    ) {
                        Text("Cancel")
                    }
                }
                else {
                    Text(
                        text = "No object selected",
                        color = MaterialTheme.colors.secondary,
                        modifier = Modifier.absoluteOffset(0.dp, 70.dp)
                    )
                    Button(
                        onClick = {
                            haptic.performHapticFeedback(HapticFeedbackType.LongPress)
                            sendShoot.value = true
                        },
                        shape = CircleShape,
                        modifier = Modifier.size(100.dp)

                    ) {
                        Text("Shoot")
                    }
                }
            }
        }
        LaunchedEffect(Unit) {
            focusRequester.requestFocus()
            haptic.performHapticFeedback(HapticFeedbackType.LongPress)
            delay(100L)
            haptic.performHapticFeedback(HapticFeedbackType.LongPress)
            delay(100L)
            haptic.performHapticFeedback(HapticFeedbackType.LongPress)
        }
    }
    /**
     * Displays loadingMessage on the screen.
     * Calls the start function of connectionManager once the application is done loading.
     */
    @Composable
    fun LoadScreen() {
        TimeWatchConnectorTheme {
            Box(
                modifier = Modifier
                    .fillMaxSize()
                    .background(MaterialTheme.colors.background)
                    .focusable()
                    .onRotaryScrollEvent { event ->
                        Log.d("RotaryInput", "ScrollEvent: ${event.verticalScrollPixels}")
                        true
                    },
                contentAlignment = Alignment.Center
            ) {

                Text(
                    text = loadingMessage.value,
                    color = MaterialTheme.colors.primary,
                )
            }

            LaunchedEffect(Unit) {
                Log.d("WatchConnectorr", "Trying to connect")
                connectionManager.start()
            }
        }
    }
}