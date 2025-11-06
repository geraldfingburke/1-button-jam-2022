_This Readme was generated with Copilot. I just gave it the project directory and it did its thing. I'm actually really impressed._

# Content Moderator - 1 Button Jam 2022

A thought-provoking narrative game about the psychological toll of content moderation, created for the 1 Button Jam 2022.

## Overview

Content Moderator is a linear narrative experience that puts you in the shoes of a social media content moderator across three increasingly difficult days. The game explores themes of censorship, social unrest, and the human cost of maintaining "safe" online spaces.

## Gameplay

**Controls:**

- **Space Bar** - Your only input. Press to advance through content, flag posts, and navigate the interface.

**Mechanics:**

- Review user-generated content (images with descriptions)
- Navigate through login screens and terms of service updates
- Experience the escalating psychological pressure of content moderation work
- Watch as platform policies become increasingly restrictive over time

## Story Structure

### Day 1 - "Getting Started"

- Introduction to content moderation work
- Basic community guidelines (hate groups, explicit material, violence)
- Relatively straightforward content decisions
- 10 pieces of content to review

### Day 2 - "Escalation" (3 Months Later)

- Updated terms include restrictions on "false information" and political harassment
- Content becomes more politically charged and ambiguous
- Social unrest themes emerge in user posts
- 10 pieces of content to review

### Day 3 - "Breaking Point" (2 Weeks Later)

- Even more restrictive terms added (war depictions, contested zones)
- Highly charged political and social content
- The platform becomes inaccessible in certain regions
- 8 pieces of content to review
- The game ends with service unavailability

## Technical Details

**Engine:** Unity 2D  
**Platform:** PC  
**Genre:** Narrative/Simulation  
**Development Time:** Game Jam (likely 48-72 hours)

### Key Components

- `GameManager.cs` - Main game controller handling the progression through three days
- Dynamic text system with configurable help text, terms of service, and content descriptions
- Image display system for user-generated content simulation
- Transition system between days with time skips

### Assets

- Background sprites for different interface screens (login, terms, work area)
- Content images for each day (d1i1-10.png, d2i1-10.png, d3i1-8.png)
- UI screens and panels
- TextMeshPro integration for dynamic text display

## Themes & Commentary

The game serves as social commentary on:

- **Platform Policy Evolution**: How content policies become increasingly restrictive over time
- **Moderator Burnout**: The psychological impact of constantly reviewing disturbing content
- **Censorship Creep**: The gradual expansion of what constitutes "harmful" content
- **Political Polarization**: How social media platforms handle politically charged content
- **Regional Restrictions**: How platforms become unavailable in certain jurisdictions

## Installation & Running

1. Open the project in Unity (compatible with Unity 2019.4 LTS or later)
2. Load the `SampleScene` in the Scenes folder
3. Press Play to start the experience
4. Use the Space bar to interact with all elements

## Game Jam Context

Created for the **1 Button Jam 2022**, this game demonstrates how powerful storytelling can be achieved with minimal input mechanics. The constraint of using only one button (Space) forces players to become complicit in the content moderation process, unable to protest or resist the increasingly restrictive policies.

## Content Warning

This game deals with themes of:

- Political violence and social unrest
- Censorship and authoritarianism
- Psychological stress and workplace trauma
- Current political events and social issues

The content is presented in a stylized, social media context but may be disturbing to some players.

---

_A game about the human cost of keeping the internet "safe."_
