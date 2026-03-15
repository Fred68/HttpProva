<?php
session_start();
include 'php/server.inc';
$x = new Connessione();
$x->ReadPost();
$x->ShowPost();
$x->ProcessPost();
?>